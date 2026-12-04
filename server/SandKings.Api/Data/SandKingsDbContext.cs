using Microsoft.EntityFrameworkCore;
using SandKings.Api.Models;

namespace SandKings.Api.Data;

public sealed class SandKingsDbContext(DbContextOptions<SandKingsDbContext> options)
    : DbContext(options)
{
    public DbSet<PlayerProfile> Players => Set<PlayerProfile>();
    public DbSet<PlayerResources> Resources => Set<PlayerResources>();
    public DbSet<ResourceLedgerEntry> ResourceLedgerEntries => Set<ResourceLedgerEntry>();
    public DbSet<GameEventDefinition> GameEvents => Set<GameEventDefinition>();
    public DbSet<EventParticipation> EventParticipations => Set<EventParticipation>();
    public DbSet<EventRewardClaim> EventRewardClaims => Set<EventRewardClaim>();
    public DbSet<PlayerHero> PlayerHeroes => Set<PlayerHero>();
    public DbSet<HeroDefinition> HeroDefinitions => Set<HeroDefinition>();
    public DbSet<BattleReport> BattleReports => Set<BattleReport>();
    public DbSet<BuildingDefinition> BuildingDefinitions => Set<BuildingDefinition>();
    public DbSet<PlayerBuilding> PlayerBuildings => Set<PlayerBuilding>();
    public DbSet<UnitDefinition> UnitDefinitions => Set<UnitDefinition>();
    public DbSet<PlayerArmy> PlayerArmies => Set<PlayerArmy>();
    public DbSet<ArmyTrainingQueue> ArmyTrainingQueues => Set<ArmyTrainingQueue>();
    public DbSet<BackgroundJob> BackgroundJobs => Set<BackgroundJob>();
    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();
    public DbSet<ArchiveRecord> ArchiveRecords => Set<ArchiveRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var player = modelBuilder.Entity<PlayerProfile>();
        player.ToTable("players");
        player.HasKey(x => x.Id);
        player.Property(x => x.DisplayName).HasMaxLength(32).IsRequired();
        player.HasIndex(x => x.DisplayName).IsUnique();

        var resources = modelBuilder.Entity<PlayerResources>();
        resources.ToTable("player_resources");
        resources.HasKey(x => x.PlayerId);
        resources.Property(x => x.Gold).IsRequired();
        resources.Property(x => x.Food).IsRequired();
        resources.Property(x => x.Stone).IsRequired();
        resources.Property(x => x.Wood).IsRequired();
        resources.HasOne<PlayerProfile>().WithOne().HasForeignKey<PlayerResources>(x => x.PlayerId);

        var ledger = modelBuilder.Entity<ResourceLedgerEntry>();
        ledger.ToTable("resource_ledger");
        ledger.HasKey(x => x.Id);
        ledger.Property(x => x.ReasonCode).HasMaxLength(64).IsRequired();
        ledger.HasIndex(x => new { x.PlayerId, x.OccurredAtUtc });
        ledger.HasIndex(x => new { x.PlayerId, x.OperationId }).IsUnique();

        var gameEvent = modelBuilder.Entity<GameEventDefinition>();
        gameEvent.ToTable("game_events");
        gameEvent.HasKey(x => x.Id);
        gameEvent.Property(x => x.ContentId).HasMaxLength(128).IsRequired();
        gameEvent.Property(x => x.TimeZoneId).HasMaxLength(64).IsRequired();
        gameEvent.HasIndex(x => x.ContentId).IsUnique();

        var participation = modelBuilder.Entity<EventParticipation>();
        participation.ToTable("event_participations");
        participation.HasKey(x => x.Id);
        participation.HasIndex(x => new { x.EventId, x.PlayerId }).IsUnique();

        var claim = modelBuilder.Entity<EventRewardClaim>();
        claim.ToTable("event_reward_claims");
        claim.HasKey(x => x.Id);
        claim.Property(x => x.RewardRuleId).HasMaxLength(128).IsRequired();
        claim.HasIndex(x => new { x.EventId, x.PlayerId, x.RewardRuleId }).IsUnique();
        claim.HasIndex(x => x.OperationId).IsUnique();

        var heroDefinition = modelBuilder.Entity<HeroDefinition>();
        heroDefinition.ToTable("hero_definitions");
        heroDefinition.HasKey(x => x.Id);
        heroDefinition.Property(x => x.Id).HasMaxLength(128).IsRequired();

        var playerHero = modelBuilder.Entity<PlayerHero>();
        playerHero.ToTable("player_heroes");
        playerHero.HasKey(x => x.Id);
        playerHero.HasIndex(x => new { x.PlayerId, x.HeroDefinitionId }).IsUnique();

        var report = modelBuilder.Entity<BattleReport>();
        report.ToTable("battle_reports");
        report.HasKey(x => x.Id);
        report.Property(x => x.ResultHash).HasMaxLength(128).IsRequired();
        report.Property(x => x.AlgorithmVersion).HasMaxLength(32).IsRequired();
        report.HasIndex(x => x.BattleId).IsUnique();
        report.HasIndex(x => x.OperationId).IsUnique();

        var buildingDefinition = modelBuilder.Entity<BuildingDefinition>();
        buildingDefinition.ToTable("building_definitions");
        buildingDefinition.HasKey(x => x.Id);
        buildingDefinition.Property(x => x.Id).HasMaxLength(128).IsRequired();

        var playerBuilding = modelBuilder.Entity<PlayerBuilding>();
        playerBuilding.ToTable("player_buildings");
        playerBuilding.HasKey(x => x.Id);
        playerBuilding.Property(x => x.Status).HasMaxLength(32).IsRequired();
        playerBuilding.HasIndex(x => new { x.PlayerId, x.BuildingDefinitionId }).IsUnique();

        var unitDefinition = modelBuilder.Entity<UnitDefinition>();
        unitDefinition.ToTable("unit_definitions");
        unitDefinition.HasKey(x => x.Id);
        unitDefinition.Property(x => x.Id).HasMaxLength(128).IsRequired();

        var playerArmy = modelBuilder.Entity<PlayerArmy>();
        playerArmy.ToTable("player_armies");
        playerArmy.HasKey(x => x.Id);
        playerArmy.HasIndex(x => new { x.PlayerId, x.UnitDefinitionId }).IsUnique();

        var training = modelBuilder.Entity<ArmyTrainingQueue>();
        training.ToTable("army_training_queue");
        training.HasKey(x => x.Id);
        training.HasIndex(x => x.OperationId).IsUnique();
        training.HasIndex(x => new { x.PlayerId, x.CompletesAtUtc, x.Status });

        var backgroundJob = modelBuilder.Entity<BackgroundJob>();
        backgroundJob.ToTable("background_jobs");
        backgroundJob.HasKey(x => x.Id);
        backgroundJob.Property(x => x.JobType).HasMaxLength(128).IsRequired();
        backgroundJob.Property(x => x.IdempotencyKey).HasMaxLength(128).IsRequired();
        backgroundJob.Property(x => x.PayloadJson).IsRequired();
        backgroundJob.HasIndex(x => x.IdempotencyKey).IsUnique();
        backgroundJob.HasIndex(x => new { x.Status, x.ScheduledAtUtc });

        var audit = modelBuilder.Entity<AdminAuditLog>();
        audit.ToTable("admin_audit_logs");
        audit.HasKey(x => x.Id);
        audit.Property(x => x.Role).HasMaxLength(32).IsRequired();
        audit.Property(x => x.Action).HasMaxLength(64).IsRequired();
        audit.Property(x => x.TargetType).HasMaxLength(64).IsRequired();
        audit.Property(x => x.TargetId).HasMaxLength(128).IsRequired();
        audit.Property(x => x.Reason).HasMaxLength(256).IsRequired();
        audit.HasIndex(x => x.OperationId).IsUnique();
        audit.HasIndex(x => new { x.AdminId, x.OccurredAtUtc });

        var archive = modelBuilder.Entity<ArchiveRecord>();
        archive.ToTable("archive_records");
        archive.HasKey(x => x.Id);
        archive.Property(x => x.AggregateType).HasMaxLength(64).IsRequired();
        archive.Property(x => x.AggregateId).HasMaxLength(128).IsRequired();
        archive.Property(x => x.SnapshotJson).IsRequired();
        archive.HasIndex(x => new { x.AggregateType, x.AggregateId }).IsUnique();
    }
}
