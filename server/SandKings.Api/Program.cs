using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var postgresConnection = builder.Configuration["ConnectionStrings:Postgres"]
    ?? "Host=127.0.0.1;Port=5432;Database=sandkings;Username=sandkings;Password=sandkings_dev_only";
var redisConnection = builder.Configuration["ConnectionStrings:Redis"]
    ?? "127.0.0.1:6379";

builder.Services.AddDbContext<SandKingsDbContext>(options =>
    options.UseNpgsql(postgresConnection));

builder.Services.AddScoped<IResourceEconomyService, ResourceEconomyService>();
builder.Services.AddScoped<IEventManagementService, EventManagementService>();
builder.Services.AddScoped<IStatCalculationEngine, StatCalculationEngine>();
builder.Services.AddScoped<IHeroService, HeroService>();
builder.Services.AddScoped<IBattleEngine, BattleEngine>();
builder.Services.AddScoped<BattleReportService>();
builder.Services.AddScoped<IBattleResolutionService, BattleResolutionService>();
builder.Services.AddScoped<IBuildingService, BuildingService>();
builder.Services.AddScoped<IArmyService, ArmyService>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddHostedService<SandKings.Api.Infrastructure.BackgroundWorker>();

builder.Services
    .AddHealthChecks()
    .AddNpgSql(postgresConnection, name: "postgres", tags: ["ready"])
    .AddRedis(redisConnection, name: "redis", tags: ["ready"]);

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Ok(new
{
    service = "Sand Kings API",
    status = "running"
}));

app.MapPost("/api/players", async (CreatePlayerRequest request, SandKingsDbContext db) =>
{
    var name = request.DisplayName?.Trim();
    if (string.IsNullOrWhiteSpace(name) || name.Length > 32)
        return Results.BadRequest(new { error = "Display name must contain 1 to 32 characters." });

    var now = DateTimeOffset.UtcNow;
    var player = new PlayerProfile
    {
        Id = Guid.NewGuid(),
        DisplayName = name,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };

    db.Players.Add(player);
    db.Resources.Add(new PlayerResources
    {
        PlayerId = player.Id,
        Gold = 500,
        Food = 500,
        Stone = 250,
        Wood = 250,
        UpdatedAtUtc = now
    });
    await db.SaveChangesAsync();
    return Results.Created($"/api/players/{player.Id}", player);
});

app.MapGet("/api/players/{id:guid}", async (Guid id, SandKingsDbContext db) =>
{
    var player = await db.Players.FindAsync(id);
    return player is null ? Results.NotFound() : Results.Ok(player);
});

app.MapGet("/api/players/{id:guid}/resources", async (Guid id, SandKingsDbContext db) =>
{
    var resources = await db.Resources.FindAsync(id);
    return resources is null ? Results.NotFound() : Results.Ok(resources);
});

app.MapPost("/api/v2/players/{id:guid}/resources", async (
    Guid id,
    ResourceMutationRequest request,
    IResourceEconomyService economy,
    CancellationToken cancellationToken) =>
{
    var result = await economy.ApplyMutationAsync(id, request, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapGet("/api/v2/players/{id:guid}/resources/ledger", async (
    Guid id,
    IResourceEconomyService economy,
    CancellationToken cancellationToken) =>
{
    var ledger = await economy.GetLedgerAsync(id, cancellationToken);
    return Results.Ok(ledger);
});

app.MapPost("/api/admin/events", async (EventCreateRequest request, SandKingsDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.ContentId) || request.EndsAtUtc <= request.StartsAtUtc)
        return Results.BadRequest(new { error = "Invalid event definition." });

    var now = DateTimeOffset.UtcNow;
    var gameEvent = new GameEventDefinition
    {
        Id = Guid.NewGuid(),
        ContentId = request.ContentId,
        SchemaVersion = request.SchemaVersion,
        ContentVersion = request.ContentVersion,
        Status = request.StartsAtUtc > now ? EventStatus.Scheduled : EventStatus.Open,
        StartsAtUtc = request.StartsAtUtc,
        EndsAtUtc = request.EndsAtUtc,
        TimeZoneId = request.TimeZoneId,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };

    db.GameEvents.Add(gameEvent);
    await db.SaveChangesAsync();
    return Results.Created($"/api/events/{gameEvent.Id}", gameEvent);
});

app.MapPost("/api/events/{id:guid}/join", async (Guid id, Guid playerId, IEventManagementService events, CancellationToken cancellationToken) =>
{
    var participation = await events.JoinAsync(id, playerId, cancellationToken);
    return participation is null ? Results.BadRequest(new { error = "Event is unavailable or player is not eligible." }) : Results.Ok(participation);
});

app.MapPost("/api/events/{id:guid}/claims", async (Guid id, Guid playerId, Guid operationId, string rewardRuleId, IEventManagementService events, CancellationToken cancellationToken) =>
{
    var claim = await events.ClaimRewardAsync(id, playerId, operationId, rewardRuleId, cancellationToken);
    return claim is null ? Results.BadRequest(new { error = "Reward claim is unavailable or invalid." }) : Results.Ok(claim);
});

app.MapPost("/api/v2/players/{id:guid}/heroes/upgrade", async (
    Guid id,
    HeroUpgradeRequest request,
    IHeroService heroes,
    CancellationToken cancellationToken) =>
{
    var result = await heroes.UpgradeAsync(id, request, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/v2/battles/resolve", async (
    BattleSnapshot snapshot,
    IBattleResolutionService resolution,
    CancellationToken cancellationToken) =>
{
    var (result, report) = await resolution.ResolveAsync(snapshot, cancellationToken);
    return Results.Ok(new { result, report });
});

app.MapGet("/api/v2/battles/{battleId:guid}/report", async (
    Guid battleId,
    BattleReportService reports,
    CancellationToken cancellationToken) =>
{
    var report = await reports.GetAsync(battleId, cancellationToken);
    return report is null ? Results.NotFound() : Results.Ok(report);
});

app.MapPost("/api/v2/players/{id:guid}/buildings", async (
    Guid id,
    BuildingCreateRequest request,
    SandKingsDbContext db,
    CancellationToken cancellationToken) =>
{
    var definition = await db.BuildingDefinitions.FirstOrDefaultAsync(item => item.Id == request.BuildingDefinitionId, cancellationToken);
    if (definition is null)
        return Results.BadRequest(new { error = "Building definition not found." });

    var existing = await db.PlayerBuildings.FirstOrDefaultAsync(item => item.PlayerId == id && item.BuildingDefinitionId == definition.Id, cancellationToken);
    if (existing is not null)
        return Results.Conflict(new { error = "Player already owns this building type." });

    var building = new PlayerBuilding
    {
        Id = Guid.NewGuid(),
        PlayerId = id,
        BuildingDefinitionId = definition.Id,
        Level = 1,
        Status = "ready",
        UpdatedAtUtc = DateTimeOffset.UtcNow
    };

    db.PlayerBuildings.Add(building);
    await db.SaveChangesAsync(cancellationToken);
    return Results.Created($"/api/v2/buildings/{building.Id}", building);
});

app.MapGet("/api/v2/players/{id:guid}/buildings", async (
    Guid id,
    SandKingsDbContext db,
    CancellationToken cancellationToken) =>
{
    var buildings = await db.PlayerBuildings.AsNoTracking()
        .Where(item => item.PlayerId == id)
        .ToListAsync(cancellationToken);
    return Results.Ok(buildings);
});

app.MapPost("/api/v2/players/{id:guid}/buildings/{buildingId:guid}/upgrade", async (
    Guid id,
    Guid buildingId,
    BuildingUpgradeRequest request,
    IBuildingService buildings,
    CancellationToken cancellationToken) =>
{
    if (request.BuildingId != buildingId)
        return Results.BadRequest(new { error = "BuildingId mismatch." });

    var result = await buildings.StartUpgradeAsync(id, request, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/v2/players/{id:guid}/buildings/{buildingId:guid}/complete", async (
    Guid id,
    Guid buildingId,
    IBuildingService buildings,
    CancellationToken cancellationToken) =>
{
    var result = await buildings.CompleteUpgradeAsync(id, buildingId, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/v2/players/{id:guid}/army/train", async (
    Guid id,
    ArmyTrainingRequest request,
    IArmyService army,
    CancellationToken cancellationToken) =>
{
    var result = await army.StartTrainingAsync(id, request, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapPost("/api/v2/players/{id:guid}/army/training/{queueId:guid}/complete", async (
    Guid id,
    Guid queueId,
    IArmyService army,
    CancellationToken cancellationToken) =>
{
    var result = await army.CompleteTrainingAsync(id, queueId, cancellationToken);
    return result.Applied ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapGet("/api/v2/players/{id:guid}/army", async (
    Guid id,
    SandKingsDbContext db,
    CancellationToken cancellationToken) =>
{
    var armies = await db.PlayerArmies.AsNoTracking()
        .Where(item => item.PlayerId == id)
        .ToListAsync(cancellationToken);
    return Results.Ok(armies);
});

app.MapPost("/api/v2/admin/jobs", async (
    BackgroundJobCreateRequest request,
    IBackgroundJobService jobs,
    CancellationToken cancellationToken) =>
{
    var job = await jobs.EnqueueAsync(request, cancellationToken);
    return Results.Ok(job);
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SandKingsDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();