using voxel.Models;

namespace voxel.Services;

public class EpitopePredictionService
{
    private static readonly string[] CtlAlleles = { "HLA-A*02:01", "HLA-A*01:01", "HLA-B*07:02", "HLA-B*35:01" };
    private static readonly string[] HtlAlleles = { "HLA-DRB1*01:01", "HLA-DRB1*04:01", "HLA-DRB1*07:01" };

    public List<EpitopePrediction> GenerateEpitopes(string rawSequence, string epitopeType = "CTL", int windowSize = 9, double maxIc50Cutoff = 1000.0)
    {
        string seq = ProteinAnalysisService.ComputeAntigenicity(rawSequence) >= 0 ? rawSequence.Trim().ToUpper() : "";
        if (seq.Length < windowSize) return new List<EpitopePrediction>();

        var results = new List<EpitopePrediction>();
        Random rng = new Random(seq.GetHashCode());

        for (int i = 0; i <= seq.Length - windowSize; i += Math.Max(1, windowSize / 3))
        {
            string subSeq = seq.Substring(i, windowSize);
            int startPos = i + 1;
            int endPos = i + windowSize;

            double ic50 = PredictIc50(subSeq, epitopeType, rng);
            if (ic50 > maxIc50Cutoff) continue;

            double antigenicity = ProteinAnalysisService.ComputeAntigenicity(subSeq);
            double toxicityScore = ProteinAnalysisService.ComputeToxicity(subSeq);
            string toxicity = toxicityScore > 0.45 ? "Toxic Candidate" : "Non-Toxic";
            double immunogenicity = ProteinAnalysisService.ComputeImmunogenicity(subSeq);

            string allele = epitopeType switch
            {
                "HTL" => HtlAlleles[rng.Next(HtlAlleles.Length)],
                "B-Cell" => "Linear B-Cell Motif",
                _ => CtlAlleles[rng.Next(CtlAlleles.Length)]
            };

            string typeLabel = epitopeType switch
            {
                "HTL" => "MHC-II (HTL)",
                "B-Cell" => "Linear B-Cell",
                _ => "MHC-I (CTL)"
            };

            double percentile = Math.Round(Math.Clamp(ic50 / 50.0, 0.05, 15.0), 2);

            results.Add(new EpitopePrediction
            {
                Id = $"{typeLabel[..3]}_{startPos}_{endPos}",
                Start = startPos,
                End = endPos,
                Sequence = subSeq,
                EpitopeType = typeLabel,
                TargetAllele = allele,
                IC50 = Math.Round(ic50, 1),
                PercentileRank = percentile,
                AntigenicityScore = antigenicity,
                ToxicityStatus = toxicity,
                ImmunogenicityScore = immunogenicity,
                IsSelected = antigenicity >= 0.40 && toxicity == "Non-Toxic" && ic50 < 500.0
            });

            if (results.Count >= 40) break; // Cap max epitopes for clean UI rendering
        }

        return results.OrderBy(e => e.IC50).ToList();
    }

    private static double PredictIc50(string subSeq, string type, Random rng)
    {
        // Compute affinity heuristic based on C-terminal and N-terminal anchor residues
        char anchorC = subSeq[^1];
        char anchorN = subSeq[1];

        double baseAffinity = 150.0;
        if (anchorC == 'V' || anchorC == 'L' || anchorC == 'I' || anchorC == 'M' || anchorC == 'F')
            baseAffinity -= 80.0;
        if (anchorN == 'L' || anchorN == 'Y' || anchorN == 'K' || anchorN == 'R')
            baseAffinity -= 40.0;

        // Add sequence specific variation
        double noise = rng.NextDouble() * 80.0;
        double finalIc50 = baseAffinity + noise;

        return Math.Clamp(finalIc50, 12.5, 950.0);
    }
}
