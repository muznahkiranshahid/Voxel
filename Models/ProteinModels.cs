namespace voxel.Models;

public class ProteinSequenceInput
{
    public string Header { get; set; } = string.Empty;
    public string Sequence { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class PhysicochemicalProperties
{
    public int Length { get; set; }
    public double MolecularWeightDa { get; set; }
    public double MolecularWeightKDa => Math.Round(MolecularWeightDa / 1000.0, 2);
    public double IsoelectricPoint { get; set; }
    public double InstabilityIndex { get; set; }
    public string InstabilityStatus => InstabilityIndex < 40.0 ? "Stable (< 40)" : "Unstable (≥ 40)";
    public double AliphaticIndex { get; set; }
    public double GRAVY { get; set; } // Grand average of hydropathicity
    public int ExtinctionCoefficient { get; set; }
}

public class ProteinAnalysisResult
{
    public string Header { get; set; } = "Sequence";
    public string RawSequence { get; set; } = string.Empty;
    public PhysicochemicalProperties Properties { get; set; } = new();
    public double AntigenicityScore { get; set; }
    public string AntigenicityStatus => AntigenicityScore >= 0.40 ? "Probable Antigen" : "Non-Antigen";
    public double ToxicityScore { get; set; }
    public string ToxicityStatus => ToxicityScore > 0.45 ? "Toxic Candidate" : "Non-Toxic";
    public double ImmunogenicityScore { get; set; }
    public string ImmunogenicityStatus => ImmunogenicityScore >= 0.50 ? "High Immunogenic" : "Low Immunogenic";
    public double AllergenicityScore { get; set; }
    public string AllergenicityStatus => AllergenicityScore >= 0.55 ? "Probable Allergen" : "Non-Allergen";
    public Dictionary<char, int> AminoAcidCounts { get; set; } = new();
}

public class EpitopePrediction
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public int Start { get; set; }
    public int End { get; set; }
    public string Sequence { get; set; } = string.Empty;
    public int Length => Sequence.Length;
    public string EpitopeType { get; set; } = "MHC-I (CTL)"; // CTL, HTL, B-Cell
    public string TargetAllele { get; set; } = "HLA-A*02:01";
    public double IC50 { get; set; } // nM
    public double PercentileRank { get; set; }
    public double AntigenicityScore { get; set; }
    public string ToxicityStatus { get; set; } = "Non-Toxic";
    public double ImmunogenicityScore { get; set; }
    public bool IsSelected { get; set; } = true;
}

public class MhcFilterRequest
{
    public double MaxIC50 { get; set; } = 500.0;
    public double MinAntigenicity { get; set; } = 0.40;
    public bool OnlyNonToxic { get; set; } = true;
    public double MinImmunogenicity { get; set; } = 0.20;
    public string SelectedAllele { get; set; } = "ALL";
    public string EpitopeTypeFilter { get; set; } = "ALL";
}

public class PivotSummaryItem
{
    public string GroupKey { get; set; } = string.Empty; // e.g. Allele name or Type
    public int TotalCount { get; set; }
    public double AverageIC50 { get; set; }
    public int HighAntigenicCount { get; set; }
    public int NonToxicCount { get; set; }
    public int HighImmunogenicCount { get; set; }
}

public class VaccineConstructRequest
{
    public string AdjuvantName { get; set; } = "50S Ribosomal Protein L7/L12";
    public string AdjuvantSequence { get; set; } = "MAKLSTDELLDAFKEMTLLELSDFVKKFEETFEVTAAAPVAVAAAGAAPAGAAVEAAEEQSEFDVILEAAGDKKIGVIKVVREIVSGLGLKEAKDLVDGAPKPLLEKVAKEAADEAKAKLEAAGATVTVK";
    public string AdjuvantLinker { get; set; } = "EAAAK";
    public string CtlLinker { get; set; } = "AAY";
    public string HtlLinker { get; set; } = "GPGPG";
    public string BcellLinker { get; set; } = "KK";
    public string CTerminalTag { get; set; } = "HHHHHH";
    public List<EpitopePrediction> SelectedEpitopes { get; set; } = new();
}

public class VaccineConstructResult
{
    public string AssembledSequence { get; set; } = string.Empty;
    public int SequenceLength => AssembledSequence.Length;
    public double MolecularWeightKDa { get; set; }
    public double IsoelectricPoint { get; set; }
    public double InstabilityIndex { get; set; }
    public string InstabilityStatus => InstabilityIndex < 40.0 ? "Stable (< 40)" : "Unstable (≥ 40)";
    public double GRAVY { get; set; }
    public double AntigenicityScore { get; set; }
    public string AntigenicityStatus => AntigenicityScore >= 0.50 ? "High Antigenic Candidate" : "Moderate Antigenic";
    public string AllergenicityStatus { get; set; } = "Non-Allergen";
    public string ToxicityStatus { get; set; } = "Non-Toxic";
    public double EColiSolubilityScore { get; set; }
    public string SolubilityStatus => EColiSolubilityScore >= 0.45 ? "Soluble upon Overexpression" : "Potentially Insoluble";
    public double AlphaHelixPercent { get; set; }
    public double BetaSheetPercent { get; set; }
    public double CoilPercent { get; set; }
    public int CtlCount { get; set; }
    public int HtlCount { get; set; }
    public int BCellCount { get; set; }
    public List<ConstructComponent> Architecture { get; set; } = new();
}

public class ConstructComponent
{
    public string Type { get; set; } = string.Empty; // Adjuvant, Linker, CTL, HTL, B-Cell, Tag
    public string Name { get; set; } = string.Empty;
    public string Sequence { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#7c3aed";
}

// Population Coverage Models
public class PopulationCoverageRequest
{
    public List<EpitopePrediction> Epitopes { get; set; } = new();
    public List<string> TargetRegions { get; set; } = new() { "World", "East Asia", "South Asia", "Europe", "North America", "Sub-Saharan Africa", "Latin America" };
}

public class AlleleCoverageDetail
{
    public string Allele { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public double Frequency { get; set; } // e.g. 0.28 (28%)
    public int MatchingEpitopesCount { get; set; }
    public List<string> MatchingEpitopeSequences { get; set; } = new();
}

public class PopulationCoverageRegion
{
    public string RegionName { get; set; } = string.Empty;
    public double CoveragePercentage { get; set; } // e.g. 96.4%
    public double AverageEpitopesPerPerson { get; set; }
    public double PC90EpitopeCount { get; set; } // Epitopes required for 90% coverage
    public List<AlleleCoverageDetail> AlleleDetails { get; set; } = new();
}

public class PopulationCoverageResult
{
    public double GlobalCoveragePercentage { get; set; }
    public double GlobalAverageHitsPerPerson { get; set; }
    public List<PopulationCoverageRegion> RegionalCoverages { get; set; } = new();
    public List<AlleleCoverageDetail> TopAllelesCovered { get; set; } = new();
    public List<double> CumulativeCoverageCurve { get; set; } = new(); // % per epitope count added
    public string RecommendedMinEpitopeSet { get; set; } = string.Empty;
}

// Docking & Structure Models
public class DockingRequest
{
    public string ConstructSequence { get; set; } = string.Empty;
    public string TargetReceptor { get; set; } = "TLR4 / MD-2 Complex (PDB: 3FXI)"; 
    public int SearchExhaustiveness { get; set; } = 8; // 4=Fast, 8=Standard, 16=Exhaustive
    public string DockingMode { get; set; } = "Active Site / Binding Groove"; // Active Site vs Blind Global
}

public class DockingResidueInteraction
{
    public int VaccineResidueNo { get; set; }
    public string VaccineResidue { get; set; } = string.Empty;
    public int ReceptorResidueNo { get; set; }
    public string ReceptorResidue { get; set; } = string.Empty;
    public string InteractionType { get; set; } = "H-Bond"; // H-Bond, Salt Bridge, Hydrophobic, Ionic, Pi-Pi Stacking
    public double DistanceAngstrom { get; set; }
    public double EnergyScore { get; set; }
    public string AtomDonorAcceptor { get; set; } = string.Empty; // e.g., "NZ -> OD1"
}

public class DockingEnergyDecomposition
{
    public double VanDerWaalsEnergy { get; set; } // kcal/mol
    public double ElectrostaticEnergy { get; set; } // kcal/mol
    public double HydrogenBondEnergy { get; set; } // kcal/mol
    public double DesolvationFreeEnergy { get; set; } // kcal/mol
    public double TorsionalEntropyPenalty { get; set; } // kcal/mol
    public double TotalBindingEnergy => Math.Round(VanDerWaalsEnergy + ElectrostaticEnergy + HydrogenBondEnergy + DesolvationFreeEnergy + TorsionalEntropyPenalty, 2);
}

public class DockingPose
{
    public int PoseNumber { get; set; } = 1;
    public double BindingEnergyG { get; set; } // kcal/mol
    public double DissociationConstantKd { get; set; } // nM
    public string KdFormatted { get; set; } = string.Empty;
    public double RmsdFromBest { get; set; } // Å
    public int HBondsCount { get; set; }
    public int SaltBridgesCount { get; set; }
    public int HydrophobicContactsCount { get; set; }
    public double SurfaceAreaBuried { get; set; } // Å²
    public int ClusterSize { get; set; } // Number of conformations in cluster
    public DockingEnergyDecomposition EnergyDecomposition { get; set; } = new();
    public List<DockingResidueInteraction> Interactions { get; set; } = new();
    public List<Node3DAtom> Model3DAtoms { get; set; } = new();
    public string PdbStructureData { get; set; } = string.Empty;
}

public class RamachandranPoint
{
    public int ResidueIndex { get; set; }
    public string ResidueName { get; set; } = string.Empty;
    public char AminoAcid { get; set; }
    public double Phi { get; set; } // Dihedral phi angle (-180 to +180)
    public double Psi { get; set; } // Dihedral psi angle (-180 to +180)
    public string Region { get; set; } = "CoreFavored"; // CoreFavored, Allowed, Outlier
    public string SecondaryStructureType { get; set; } = "AlphaHelix"; // AlphaHelix, BetaSheet, Loop
    public string ColorHex { get; set; } = "#10b981";
}

public class DockingResult
{
    public string ReceptorName { get; set; } = string.Empty;
    public string ReceptorPdbId { get; set; } = "3FXI";
    public string ReceptorDescription { get; set; } = string.Empty;
    public double BindingEnergyG { get; set; } // kcal/mol e.g. -14.8
    public double DissociationConstantKd { get; set; } // nM e.g. 1.25
    public string KdFormatted { get; set; } = string.Empty;
    public int HBondsCount { get; set; }
    public int SaltBridgesCount { get; set; }
    public int HydrophobicContactsCount { get; set; }
    public double SurfaceAreaBuried { get; set; } // Å²
    public double RamachandranFavoredPercent { get; set; }
    public double RamachandranAllowedPercent { get; set; }
    public double RamachandranOutlierPercent { get; set; }
    public double Rmsd { get; set; } // Å
    public DockingEnergyDecomposition EnergyDecomposition { get; set; } = new();
    public List<DockingPose> Poses { get; set; } = new();
    public int SelectedPoseIndex { get; set; } = 0;
    public List<RamachandranPoint> RamachandranPoints { get; set; } = new();
    public List<DockingResidueInteraction> TopInteractions { get; set; } = new();
    public string PdbStructureData { get; set; } = string.Empty;
    public List<Node3DAtom> Model3DAtoms { get; set; } = new();
}

public class Node3DAtom
{
    public int Id { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }
    public string Element { get; set; } = "C";
    public string AtomName { get; set; } = "CA";
    public string ColorHex { get; set; } = "#7c3aed";
    public string ResidueName { get; set; } = "ALA";
    public int ResidueNumber { get; set; } = 1;
    public string Chain { get; set; } = "A"; // A=Vaccine Construct, B/C/D=Receptor
    public string StructureType { get; set; } = "Helix"; // Helix, Sheet, Loop, Receptor
    public double BFactor { get; set; } = 20.0;
}

// Cleavage & TAP Transport Models
public class CleavageSiteItem
{
    public int Position { get; set; }
    public char Residue { get; set; }
    public string Junction { get; set; } = string.Empty;
    public double CleavageScore { get; set; }
    public bool IsCleaved { get; set; }
    public string ProteasomeType { get; set; } = "Immunoproteasome 20S/26S";
    public double TapTransportScore { get; set; }
    public string Assessment { get; set; } = "Optimal Cleavage";
}

public class CleavagePredictionResult
{
    public string Sequence { get; set; } = string.Empty;
    public List<CleavageSiteItem> Sites { get; set; } = new();
    public int TotalCleavageSites { get; set; }
    public double AverageCleavageScore { get; set; }
    public double TapTransportEfficiency { get; set; }
    public string OverallProcessingStatus { get; set; } = "High Processing Efficiency";
    public List<string> GeneratedPeptideFragments { get; set; } = new();
}

// Immune Simulation Models
public class ImmuneSimulationRequest
{
    public List<int> InjectionDays { get; set; } = new() { 0, 14, 28 };
    public double AntigenDoseUg { get; set; } = 50.0;
    public int TotalSimulationDays { get; set; } = 60;
    public bool IncludeAdjuvantBoost { get; set; } = true;
}

public class ImmuneSimDayPoint
{
    public int Day { get; set; }
    public double AntigenLevel { get; set; }
    public double IgM { get; set; }
    public double IgG1 { get; set; }
    public double IgG2 { get; set; }
    public double TotalIgG => IgG1 + IgG2;
    public double ActiveCTL { get; set; }
    public double MemoryCTL { get; set; }
    public double ActiveHTL { get; set; }
    public double MemoryHTL { get; set; }
    public double PlasmaCells { get; set; }
    public double InterferonGamma { get; set; }
    public double Interleukin2 { get; set; }
    public double Interleukin12 { get; set; }
    public double TgfBeta { get; set; }
}

public class ImmuneSimulationResult
{
    public List<ImmuneSimDayPoint> TimeSeries { get; set; } = new();
    public double PeakIgGTiter { get; set; }
    public int DayOfPeakIgG { get; set; }
    public double MemoryCellPersistenceIndex { get; set; }
    public double CytokineResponseScore { get; set; }
    public string ImmunogenicityVerdict { get; set; } = "Robust Humoral & Cellular Immunity";
    public string SimulationSummary { get; set; } = string.Empty;
}
