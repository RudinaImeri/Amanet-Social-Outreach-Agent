using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Amanet.Infrastructure.Persistence.Configurations;

internal sealed class SearchQueryConfiguration : IEntityTypeConfiguration<SearchQuery>
{
    public void Configure(EntityTypeBuilder<SearchQuery> builder)
    {
        builder.ToTable("search_queries");
        builder.HasKey(query => query.Id);

        builder.Property(query => query.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(query => query.QueryText)
            .HasColumnName("query_text")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(query => query.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(query => query.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(query => query.CreatedAtUtc);
        builder.HasIndex(query => query.Status);

        builder.HasMany<SocialPost>()
            .WithOne()
            .HasForeignKey(post => post.SearchQueryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
