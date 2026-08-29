using voxel.Models;

namespace voxel.Services;

public class VaccineStateService
{
    public event Action? OnChange;

    public int ActiveTab { get; set; } = 1;

    public ProteinSequenceInput CurrentInput { get; set; } = new()
    {
        Header = "SARS-CoV-2 Spike Glycoprotein (Partial S1 Domain)",
        Sequence = "VNLTTRTQLPPAYTNSFTRGVYYPDKVFRSSVLHSTQDLFLPFFSNVTWFHAIHVSGTNGTKRFDNPVLPFNDGVYFASTEKSNIIRGWIFGTTLDSKTQSLLIVNNATNVVIKVCEFQFCNDPFLGVYYHKNNKSWMESEFRVYSSANNCTFEYVSQPFLMDLEGKQGNFKNLREFVFKNIDGYFKIYSKHTPINLVRDLPQGFSALEPLVDLPIGINITRFQTLLALHRSYLTPGDSSSGWTAGAAAYYVGYLQPRTFLLKYNENGTITDAVDCALDPLSETKCTLKSFTVEKGIYQTSNFRVQPTESIVRFPNITNLCPFGEVFNATRFASVYAWNRKRISNCVADYSVLYNSASFSTFKCYGVSPTKLNDLCFTNVYADSFVIRGDEVRQIAPGQTGKIADYNYKLPDDFTGCVIAWNSNNLDSKVGGNYNYLYRLFRKSNLKPFERDISTEIYQAGSTPCNGVEGFNCYFPLQSYGFQPTNGVGYQPYRVVVLSFELLHAPATVCGPKKSTNLVKNKCVNFNFNGLTGTGVLTESNKKFLPFQQFGRDIADTTDAVRDPQTLEILDITPCSFGGVSVITPGTNTSNQVAVLYQDVNCTEVPVAIHADQLTPTWRVYSTGSNVFQTRAGCLIGAEHVNNSYECDIPIGAGICASYQTQTNSPRRAR"
    };

    public ProteinAnalysisResult? AnalysisResult { get; set; }
    public List<EpitopePrediction> GeneratedEpitopes { get; set; } = new();
    public List<EpitopePrediction> FilteredEpitopes { get; set; } = new();
    public VaccineConstructResult? ConstructResult { get; set; }
    public PopulationCoverageResult? CoverageResult { get; set; }
    public DockingResult? DockingResult { get; set; }
    public CleavagePredictionResult? CleavageResult { get; set; }
    public ImmuneSimulationResult? SimulationResult { get; set; }

    public void SetActiveTab(int tabIndex)
    {
        ActiveTab = tabIndex;
        NotifyStateChanged();
    }

    public void SetAnalysisResult(ProteinAnalysisResult result)
    {
        AnalysisResult = result;
        NotifyStateChanged();
    }

    public void SetGeneratedEpitopes(List<EpitopePrediction> epitopes)
    {
        GeneratedEpitopes = epitopes;
        // Auto initialize filtered list with selected ones
        FilteredEpitopes = epitopes.Where(e => e.IsSelected).ToList();
        NotifyStateChanged();
    }

    public void SetFilteredEpitopes(List<EpitopePrediction> epitopes)
    {
        FilteredEpitopes = epitopes;
        NotifyStateChanged();
    }

    public void SetConstructResult(VaccineConstructResult result)
    {
        ConstructResult = result;
        NotifyStateChanged();
    }

    public void SetCoverageResult(PopulationCoverageResult result)
    {
        CoverageResult = result;
        NotifyStateChanged();
    }

    public void SetDockingResult(DockingResult result)
    {
        DockingResult = result;
        NotifyStateChanged();
    }

    public void SetCleavageResult(CleavagePredictionResult result)
    {
        CleavageResult = result;
        NotifyStateChanged();
    }

    public void SetSimulationResult(ImmuneSimulationResult result)
    {
        SimulationResult = result;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
