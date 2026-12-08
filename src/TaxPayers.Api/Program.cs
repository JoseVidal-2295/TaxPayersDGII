using System.Reflection;
using TaxPayers.Api.Endpoints;
using TaxPayers.Api.HealthChecks;
using TaxPayers.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTaxpayerRegistry(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks().AddCheck<RegistryHealthCheck>("taxpayer-registry");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "DGII Taxpayers API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapTaxpayerEndpoints();
app.MapHealthChecks("/health");

app.Run();

// Exposes the entry point to WebApplicationFactory in the integration tests.
public partial class Program
{
}
