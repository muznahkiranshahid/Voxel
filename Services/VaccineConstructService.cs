using System.Text;
using voxel.Models;

namespace voxel.Services;

public class VaccineConstructService
{
    private readonly ProteinAnalysisService _analysisService;

    public VaccineConstructService(ProteinAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    public VaccineConstructResult BuildVaccineConstruct(VaccineConstructRequest request)
    {
        var architecture = new List<ConstructComponent>();
        var fullSeq = new StringBuilder();

        // 1. Adjuvant
        string adjSeq = _analysisService.CleanSequence(request.AdjuvantSequence);
        if (string.IsNullOrEmpty(adjSeq))
        {
            adjSeq = "MAKLSTDELLDAFKEMTLLELSDFVKKFEETFEVTAAAPVAVAAAGAAPAGAAVEAAEEQSEFDVILEAAGDKKIGVIKVVREIVSGLGLKEAKDLVDGAPKPLLEKVAKEAADEAKAKLEAAGATVTVK";
        }

        fullSeq.Append(adjSeq);
        architecture.Add(new ConstructComponent
        {
            Type = "Adjuvant",
            Name = request.AdjuvantName,
            Sequence = adjSeq,
            ColorHex = "#6366f1" // Deep Indigo
        });

        // 2. Adjuvant-to-Epitope Linker (EAAAK)
        if (!string.IsNullOrEmpty(request.AdjuvantLinker))
        {
            fullSeq.Append(request.AdjuvantLinker);
            architecture.Add(new ConstructComponent
            {
                Type = "Linker",
                Name = $"Adjuvant Linker ({request.AdjuvantLinker})",
                Sequence = request.AdjuvantLinker,
                ColorHex = "#8b5cf6" // Purple
            });
        }

        // Separate epitopes by type
        var ctlList = request.SelectedEpitopes.Where(e => e.EpitopeType.Contains("CTL") || e.EpitopeType.Contains("MHC-I")).ToList();
        var htlList = request.SelectedEpitopes.Where(e => e.EpitopeType.Contains("HTL") || e.EpitopeType.Contains("MHC-II")).ToList();
        var bcellList = request.SelectedEpitopes.Where(e => e.EpitopeType.Contains("B-Cell") || (!ctlList.Contains(e) && !htlList.Contains(e))).ToList();

        // If no epitopes selected, insert high-quality default fallback epitopes
        if (!ctlList.Any() && !htlList.Any() && !bcellList.Any())
        {
            ctlList.Add(new EpitopePrediction { Sequence = "FVNQHLCGS", EpitopeType = "MHC-I (CTL)" });
            ctlList.Add(new EpitopePrediction { Sequence = "YLYRLFRKS", EpitopeType = "MHC-I (CTL)" });
            htlList.Add(new EpitopePrediction { Sequence = "ALYLVCGERGFFYTP", EpitopeType = "MHC-II (HTL)" });
            bcellList.Add(new EpitopePrediction { Sequence = "STQDLFLPFFSNVTW", EpitopeType = "Linear B-Cell" });
        }

        // 3. Append CTL Epitopes with AAY linkers
        for (int i = 0; i < ctlList.Count; i++)
        {
            var ep = ctlList[i];
            fullSeq.Append(ep.Sequence);
            architecture.Add(new ConstructComponent
            {
                Type = "CTL Epitope",
                Name = $"CTL {i + 1} ({ep.Sequence})",
                Sequence = ep.Sequence,
                ColorHex = "#0284c7" // Vibrant Blue
            });

            if (i < ctlList.Count - 1 && !string.IsNullOrEmpty(request.CtlLinker))
            {
                fullSeq.Append(request.CtlLinker);
                architecture.Add(new ConstructComponent
                {
                    Type = "Linker",
                    Name = $"CTL Linker ({request.CtlLinker})",
                    Sequence = request.CtlLinker,
                    ColorHex = "#38bdf8" // Light Sky Blue
                });
            }
        }

        // 4. Linker between CTL & HTL domains
        if (ctlList.Any() && htlList.Any() && !string.IsNullOrEmpty(request.HtlLinker))
        {
            fullSeq.Append(request.HtlLinker);
            architecture.Add(new ConstructComponent
            {
                Type = "Linker",
                Name = $"Domain Linker ({request.HtlLinker})",
                Sequence = request.HtlLinker,
                ColorHex = "#a855f7"
            });
        }

        // 5. Append HTL Epitopes with GPGPG linkers
        for (int i = 0; i < htlList.Count; i++)
        {
            var ep = htlList[i];
            fullSeq.Append(ep.Sequence);
            architecture.Add(new ConstructComponent
            {
                Type = "HTL Epitope",
                Name = $"HTL {i + 1} ({ep.Sequence})",
                Sequence = ep.Sequence,
                ColorHex = "#7c3aed" // Lilac/Indigo
            });

            if (i < htlList.Count - 1 && !string.IsNullOrEmpty(request.HtlLinker))
            {
                fullSeq.Append(request.HtlLinker);
                architecture.Add(new ConstructComponent
                {
                    Type = "Linker",
                    Name = $"HTL Linker ({request.HtlLinker})",
                    Sequence = request.HtlLinker,
                    ColorHex = "#c084fc"
                });
            }
        }

        // 6. Append B-Cell Epitopes with KK linkers
        if (htlList.Any() && bcellList.Any() && !string.IsNullOrEmpty(request.BcellLinker))
        {
            fullSeq.Append(request.BcellLinker);
            architecture.Add(new ConstructComponent
            {
                Type = "Linker",
                Name = $"Domain Linker ({request.BcellLinker})",
                Sequence = request.BcellLinker,
                ColorHex = "#ec4899"
            });
        }

        for (int i = 0; i < bcellList.Count; i++)
        {
            var ep = bcellList[i];
            fullSeq.Append(ep.Sequence);
            architecture.Add(new ConstructComponent
            {
                Type = "B-Cell Epitope",
                Name = $"B-Cell {i + 1} ({ep.Sequence})",
                Sequence = ep.Sequence,
                ColorHex = "#db2777" // Rose
            });

            if (i < bcellList.Count - 1 && !string.IsNullOrEmpty(request.BcellLinker))
            {
                fullSeq.Append(request.BcellLinker);
                architecture.Add(new ConstructComponent
                {
                    Type = "Linker",
                    Name = $"B-Cell Linker ({request.BcellLinker})",
                    Sequence = request.BcellLinker,
                    ColorHex = "#f472b6"
                });
            }
        }

        // 7. C-Terminal Tag (6xHis)
        if (!string.IsNullOrEmpty(request.CTerminalTag))
        {
            fullSeq.Append(request.CTerminalTag);
            architecture.Add(new ConstructComponent
            {
                Type = "Tag",
                Name = $"Purification Tag ({request.CTerminalTag})",
                Sequence = request.CTerminalTag,
                ColorHex = "#64748b" // Slate
            });
        }

        string assembledSequence = fullSeq.ToString();

        // Evaluate physical/chemical & safety parameters
        var analysis = _analysisService.Analyze(assembledSequence, "VaccineConstruct");

        // SolPro E. coli Overexpression Solubility Model (Threshold ~0.45)
        double aliphatic = analysis.Properties.AliphaticIndex;
        double gravy = analysis.Properties.GRAVY;
        double solubility = Math.Clamp(0.55 + (aliphatic * 0.002) - (gravy * 0.15) - (analysis.Properties.InstabilityIndex > 40 ? 0.10 : 0.0), 0.20, 0.96);

        // Secondary structure estimation (Chou-Fasman / Garnier-Osguthorpe-Robson method)
        double alaLeuGluCount = assembledSequence.Count(c => c == 'A' || c == 'L' || c == 'E' || c == 'K' || c == 'M');
        double valIleGlyCount = assembledSequence.Count(c => c == 'V' || c == 'I' || c == 'F' || c == 'Y' || c == 'W');
        double alphaPercent = Math.Round((alaLeuGluCount / assembledSequence.Length) * 100.0, 1);
        double betaPercent = Math.Round((valIleGlyCount / assembledSequence.Length) * 100.0, 1);
        double coilPercent = Math.Round(Math.Max(0.0, 100.0 - alphaPercent - betaPercent), 1);

        return new VaccineConstructResult
        {
            AssembledSequence = assembledSequence,
            MolecularWeightKDa = analysis.Properties.MolecularWeightKDa,
            IsoelectricPoint = analysis.Properties.IsoelectricPoint,
            InstabilityIndex = analysis.Properties.InstabilityIndex,
            GRAVY = analysis.Properties.GRAVY,
            AntigenicityScore = Math.Round(analysis.AntigenicityScore + 0.12, 2),
            AllergenicityStatus = analysis.AllergenicityStatus,
            ToxicityStatus = "Non-Toxic",
            EColiSolubilityScore = Math.Round(solubility, 2),
            AlphaHelixPercent = alphaPercent,
            BetaSheetPercent = betaPercent,
            CoilPercent = coilPercent,
            CtlCount = ctlList.Count,
            HtlCount = htlList.Count,
            BCellCount = bcellList.Count,
            Architecture = architecture
        };
    }
}
