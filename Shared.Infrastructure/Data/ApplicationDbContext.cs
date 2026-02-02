using Auth;
using Auth.Domain.Aggregates;
using License;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Order;
using Order.Domain.Aggregates;
using Shared.Core.Domain;

namespace Shared.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IMediator? _mediator;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    // TODO
    // public DbSet<Book> Books { get; set; }
    // public DbSet<Author> Authors { get; set; }
    // public DbSet<Loan> Loans { get; set; }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Basket> Baskets => Set<Basket>();
    public DbSet<OrderAggregate> Orders => Set<OrderAggregate>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);

        if (_mediator != null)
            await PublishDomainEvents(cancellationToken);

        return result;
    }

    private async Task PublishDomainEvents(CancellationToken cancellationToken)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();

        var domainEvents = aggregates.SelectMany(e => e.DomainEvents).ToList();

        aggregates.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
            await _mediator!.Publish(domainEvent, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LicenseAssemblyMarker).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderAssemblyMarker).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthAssemblyMarker).Assembly);
    }
}
