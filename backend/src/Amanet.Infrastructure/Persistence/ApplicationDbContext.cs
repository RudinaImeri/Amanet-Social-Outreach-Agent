using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;
using Microsoft.EntityFrameworkCore;

namespace Amanet.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<SearchQuery> SearchQueries => Set<SearchQuery>();

    public DbSet<SocialPost> SocialPosts => Set<SocialPost>();

    public DbSet<LifeEventAnalysis> LifeEventAnalyses => Set<LifeEventAnalysis>();

    public DbSet<OutreachSuggestion> OutreachSuggestions => Set<OutreachSuggestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
