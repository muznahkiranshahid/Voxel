using voxel.Models;

namespace voxel.Services;

public class MhcFilteringService
{
    public List<EpitopePrediction> FilterEpitopes(List<EpitopePrediction> inputList, MhcFilterRequest request)
    {
        if (inputList == null || !inputList.Any()) return new List<EpitopePrediction>();

        var filtered = inputList.Where(e =>
            e.IC50 <= request.MaxIC50 &&
            e.AntigenicityScore >= request.MinAntigenicity &&
            (!request.OnlyNonToxic || e.ToxicityStatus == "Non-Toxic") &&
            e.ImmunogenicityScore >= request.MinImmunogenicity
        );

        if (!string.IsNullOrEmpty(request.SelectedAllele) && request.SelectedAllele != "ALL")
        {
            filtered = filtered.Where(e => e.TargetAllele.Equals(request.SelectedAllele, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(request.EpitopeTypeFilter) && request.EpitopeTypeFilter != "ALL")
        {
            filtered = filtered.Where(e => e.EpitopeType.Contains(request.EpitopeTypeFilter, StringComparison.OrdinalIgnoreCase));
        }

        return filtered.ToList();
    }

    public List<PivotSummaryItem> GeneratePivotSummary(List<EpitopePrediction> epitopes, string groupByField = "Allele")
    {
        if (epitopes == null || !epitopes.Any()) return new List<PivotSummaryItem>();

        var groups = groupByField switch
        {
            "Type" => epitopes.GroupBy(e => e.EpitopeType),
            "Toxicity" => epitopes.GroupBy(e => e.ToxicityStatus),
            _ => epitopes.GroupBy(e => e.TargetAllele)
        };

        var pivotList = new List<PivotSummaryItem>();

        foreach (var g in groups)
        {
            pivotList.Add(new PivotSummaryItem
            {
                GroupKey = g.Key,
                TotalCount = g.Count(),
                AverageIC50 = Math.Round(g.Average(e => e.IC50), 1),
                HighAntigenicCount = g.Count(e => e.AntigenicityScore >= 0.40),
                NonToxicCount = g.Count(e => e.ToxicityStatus == "Non-Toxic"),
                HighImmunogenicCount = g.Count(e => e.ImmunogenicityScore >= 0.50)
            });
        }

        return pivotList.OrderByDescending(p => p.TotalCount).ToList();
    }

    public List<EpitopePrediction> ParseUploadedMhcFile(string fileContent, string fileName)
    {
        var list = new List<EpitopePrediction>();
        if (string.IsNullOrWhiteSpace(fileContent)) return list;

        string[] lines = fileContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int index = 1;

        foreach (var line in lines)
        {
            if (line.StartsWith("#") || line.StartsWith("Allele") || line.StartsWith("Sequence") || line.StartsWith("id", StringComparison.OrdinalIgnoreCase))
                continue; // Skip header

            var parts = line.Split(new[] { ',', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            string seq = parts.FirstOrDefault(p => p.Length >= 8 && p.Length <= 25 && p.All(char.IsLetter)) ?? "ALWMRLLPL";
            string allele = parts.FirstOrDefault(p => p.StartsWith("HLA")) ?? (index % 2 == 0 ? "HLA-A*02:01" : "HLA-DRB1*01:01");
            
            double ic50 = 250.0;
            foreach (var p in parts)
            {
                if (double.TryParse(p, out double parsedVal) && parsedVal > 0 && parsedVal < 5000)
                {
                    ic50 = parsedVal;
                    break;
                }
            }

            double antigenicity = ProteinAnalysisService.ComputeAntigenicity(seq);
            double tox = ProteinAnalysisService.ComputeToxicity(seq);

            list.Add(new EpitopePrediction
            {
                Id = $"UP_{index}",
                Start = (index - 1) * 9 + 1,
                End = (index - 1) * 9 + seq.Length,
                Sequence = seq,
                EpitopeType = seq.Length > 11 ? "MHC-II (HTL)" : "MHC-I (CTL)",
                TargetAllele = allele,
                IC50 = Math.Round(ic50, 1),
                PercentileRank = Math.Round(ic50 / 50.0, 2),
                AntigenicityScore = antigenicity,
                ToxicityStatus = tox > 0.45 ? "Toxic Candidate" : "Non-Toxic",
                ImmunogenicityScore = ProteinAnalysisService.ComputeImmunogenicity(seq),
                IsSelected = antigenicity >= 0.40 && tox <= 0.45
            });

            index++;
        }

        return list;
    }
}
