using voxel;
using voxel.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add API controllers & HttpClient for Blazor frontend calls
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Add Bio-AI calculation services & shared state service
builder.Services.AddSingleton<voxel.Services.ProteinAnalysisService>();
builder.Services.AddSingleton<voxel.Services.EpitopePredictionService>();
builder.Services.AddSingleton<voxel.Services.MhcFilteringService>();
builder.Services.AddSingleton<voxel.Services.VaccineConstructService>();
builder.Services.AddSingleton<voxel.Services.PopulationCoverageService>();
builder.Services.AddSingleton<voxel.Services.StructureDockingService>();
builder.Services.AddSingleton<voxel.Services.CleavagePredictionService>();
builder.Services.AddSingleton<voxel.Services.ImmuneSimulationService>();
builder.Services.AddScoped<voxel.Services.VaccineStateService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

// Map Web API Controllers
app.MapControllers();

// Map Blazor Interactive Components
app.MapRazorComponents<voxel.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
