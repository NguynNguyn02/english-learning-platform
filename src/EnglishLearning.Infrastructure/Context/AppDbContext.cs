using Microsoft.EntityFrameworkCore;
using EnglishLearning.Domain.Models;
using EnglishLearning.Core.Data;
using EnglishLearning.Core.Domain;
using EnglishLearning.Core.Mediator;

namespace EnglishLearning.Infrastructure.Context;

public sealed class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IMediatorHandler _mediatorHandler;

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediatorHandler mediatorHandler) : base(options)
    {
        _mediatorHandler = mediatorHandler;
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        ChangeTracker.AutoDetectChangesEnabled = false;
    }

    // Thêm DbSet cho mỗi entity mới ở đây
    public DbSet<Topic> Topics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tự động áp dụng mọi IEntityTypeConfiguration trong project Domain
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Topic).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public async Task<bool> Commit()
    {
        // Phát domain event trước khi lưu, để các handler dùng chung DbContext nằm trong cùng transaction.
        await _mediatorHandler.PublishDomainEvents(this).ConfigureAwait(false);

        var success = await SaveChangesAsync() > 0;

        return success;
    }
}

public static class MediatorExtension
{
    public static async Task PublishDomainEvents<T>(this IMediatorHandler mediator, T ctx) where T : DbContext
    {
        var domainEntities = ctx.ChangeTracker
            .Entries<Entity>()
            .Where(x => x.Entity.DomainEvents != null && x.Entity.DomainEvents.Any());

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        domainEntities.ToList()
            .ForEach(entity => entity.Entity.ClearDomainEvents());

        var tasks = domainEvents
            .Select(async (domainEvent) =>
            {
                await mediator.PublishEvent(domainEvent);
            });

        await Task.WhenAll(tasks);
    }
}
