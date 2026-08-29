namespace voxel;

public class ProteinResult
{
    public int SerialNo { get; set; }
    public string SequenceSegment { get; set; } = string.Empty;
    public string Immunogenicity { get; set; } = string.Empty;
    public string Toxicity { get; set; } = string.Empty;
    public string Allergenicity { get; set; } = string.Empty;
}

public class AnalysisRequest
{
    public string Sequence { get; set; } = string.Empty;
}
