using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.RuntimeCompiler;
using Marten;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddWolverineHttp();
builder.Host.UseWolverine(opts =>
{
    opts.CodeGeneration.SourceCodeWritingEnabled = true;
    opts.CodeGeneration.TypeLoadMode = JasperFx.CodeGeneration.TypeLoadMode.Auto;
    opts.CodeGeneration.GeneratedCodeOutputPath = Path.Combine(
        AppContext.BaseDirectory,
        "WolverineGenerated"
    );

    opts.Policies.AutoApplyTransactions();
});

var martenstring = "Host=localhost;Port=5432;Database=testdb;Username=admin;password=admin";
builder
    .Services.AddMarten(options =>
    {
        options.Connection(martenstring);
        options.Events.MetadataConfig.HeadersEnabled = true;
        options.UseSystemTextJsonForSerialization();

        if (builder.Environment.IsDevelopment())
        {
            options.AutoCreateSchemaObjects = AutoCreate.All;
        }
        options.Events.UseIdentityMapForAggregates = true;
    })
    .IntegrateWithWolverine()
    .AddAsyncDaemon(JasperFx.Events.Daemon.DaemonMode.HotCold)
    .UseLightweightSessions();
builder.Services.AddSingleton<IAssemblyGenerator, AssemblyGenerator>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapWolverineEndpoints(opts =>
{
    opts.WarmUpRoutes = RouteWarmup.Eager; //Forcebuild all routes at startup
});
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.MapControllers();

return await app.RunJasperFxCommands(args);
