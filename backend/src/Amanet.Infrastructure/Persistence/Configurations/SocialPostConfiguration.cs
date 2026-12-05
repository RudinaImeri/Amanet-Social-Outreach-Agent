using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Amanet.Infrastructure.Persistence.Configurations;

internal sealed class SocialPostConfiguration : IEntityTypeConfiguration<SocialPost>
{
    public void Configure(EntityTypeBuilder<SocialPost> builder)
    {
        builder.ToTable("social_posts");
        builder.HasKey(post => post.Id);

        builder.Property(post => post.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(post => post.SearchQueryId)
            .HasColumnName("search_query_id")
            .IsRequired();

        builder.Property(post => post.Platform)
            .HasColumnName("platform")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(post => post.PostText)
            .HasColumnName("post_text")
            .HasMaxLength(10_000)
            .IsRequired();

        builder.Property(post => post.SourceReference)
            .HasColumnName("source_reference")
            .HasMaxLength(2_048);

        builder.Property(post => post.PublishedAtUtc)
            .HasColumnName("published_at_utc")
            .HasColumnType("datetimeoffset");

        builder.Property(post => post.CollectedAtUtc)
            .HasColumnName("collected_at_utc")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(post => post.IsSampleData)
            .HasColumnName("is_sample_data")
            .IsRequired();

        builder.HasIndex(post => post.SearchQueryId);
        builder.HasIndex(post => new { post.Platform, post.SourceReference });

        builder.HasMany<LifeEventAnalysis>()
            .WithOne()
            .HasForeignKey(analysis => analysis.SocialPostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
