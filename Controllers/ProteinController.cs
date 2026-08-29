using Microsoft.AspNetCore.Mvc;
using voxel.Models;
using voxel.Services;

namespace voxel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProteinController : ControllerBase
{
    private readonly ProteinAnalysisService _analysisService;
    private readonly EpitopePredictionService _epitopeService;
    private readonly MhcFilteringService _filteringService;
    private readonly VaccineConstructService _vaccineService;
    private readonly PopulationCoverageService _coverageService;
    private readonly StructureDockingService _dockingService;
    private readonly CleavagePredictionService _cleavageService;
    private readonly ImmuneSimulationService _simulationService;

    public ProteinController(
        ProteinAnalysisService analysisService,
        EpitopePredictionService epitopeService,
        MhcFilteringService filteringService,
        VaccineConstructService vaccineService,
        PopulationCoverageService coverageService,
        StructureDockingService dockingService,
        CleavagePredictionService cleavageService,
        ImmuneSimulationService simulationService)
    {
        _analysisService = analysisService;
        _epitopeService = epitopeService;
        _filteringService = filteringService;
        _vaccineService = vaccineService;
        _coverageService = coverageService;
        _dockingService = dockingService;
        _cleavageService = cleavageService;
        _simulationService = simulationService;
    }

    [HttpPost("analyze")]
    public IActionResult AnalyzeSequence([FromBody] ProteinSequenceInput request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Sequence))
        {
            return BadRequest(new { message = "Sequence input cannot be empty." });
        }

        var result = _analysisService.Analyze(request.Sequence, string.IsNullOrEmpty(request.Header) ? "Protein Sequence" : request.Header);
        return Ok(result);
    }

    [HttpPost("generate-epitopes")]
    public IActionResult GenerateEpitopes([FromBody] ProteinSequenceInput request, [FromQuery] string type = "CTL", [FromQuery] int windowSize = 9)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Sequence))
        {
            return BadRequest(new { message = "Sequence input cannot be empty." });
        }

        var epitopes = _epitopeService.GenerateEpitopes(request.Sequence, type, windowSize);
        return Ok(epitopes);
    }

    [HttpPost("filter-mhc")]
    public IActionResult FilterMhcEpitopes([FromBody] MhcFilterApiRequest request)
    {
        var filtered = _filteringService.FilterEpitopes(request.Epitopes, request.Filter);
        return Ok(filtered);
    }

    [HttpPost("pivot-mhc")]
    public IActionResult GetMhcPivotSummary([FromBody] MhcPivotApiRequest request)
    {
        var summary = _filteringService.GeneratePivotSummary(request.Epitopes, request.GroupByField);
        return Ok(summary);
    }

    [HttpPost("build-vaccine")]
    public IActionResult BuildVaccineConstruct([FromBody] VaccineConstructRequest request)
    {
        if (request == null)
        {
            return BadRequest(new { message = "Vaccine construct request parameters required." });
        }

        var construct = _vaccineService.BuildVaccineConstruct(request);
        return Ok(construct);
    }

    [HttpPost("population-coverage")]
    public IActionResult CalculatePopulationCoverage([FromBody] PopulationCoverageRequest request)
    {
        var result = _coverageService.CalculateCoverage(request.Epitopes, request.TargetRegions);
        return Ok(result);
    }

    [HttpPost("structure-docking")]
    public IActionResult DockStructure([FromBody] DockingRequest request)
    {
        var result = _dockingService.PerformDocking(request.ConstructSequence, request.TargetReceptor);
        return Ok(result);
    }

    [HttpPost("cleavage-prediction")]
    public IActionResult PredictCleavage([FromBody] string sequence)
    {
        var result = _cleavageService.PredictCleavage(sequence);
        return Ok(result);
    }

    [HttpPost("immune-simulation")]
    public IActionResult SimulateImmuneResponse([FromBody] ImmuneSimulationRequest request)
    {
        var result = _simulationService.SimulateImmuneResponse(request);
        return Ok(result);
    }
}

public class MhcFilterApiRequest
{
    public List<EpitopePrediction> Epitopes { get; set; } = new();
    public MhcFilterRequest Filter { get; set; } = new();
}

public class MhcPivotApiRequest
{
    public List<EpitopePrediction> Epitopes { get; set; } = new();
    public string GroupByField { get; set; } = "Allele";
}
