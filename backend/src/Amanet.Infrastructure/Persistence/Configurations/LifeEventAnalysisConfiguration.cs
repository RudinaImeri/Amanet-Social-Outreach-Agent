using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Amanet.Infrastructure.Persistence.Configurations;

internal sealed class LifeEventAnalysisConfiguration : IEntityTypeConfiguration<LifeEventAnalysis>
{
    public void Configure(EntityTypeBuilder<LifeEventAnalysis> builder)
    {
        builder.ToTable("life_event_analyses", table =>
            table.HasCheckConstraint("ck_life_event_analyses_confidence", "confidence >= 0 AND confidence <= 1"));
        builder.HasKey(analysis => analysis.Id);

        builder.Property(analysis => analysis.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(analysis => analysis.SocialPostId)
            .HasColumnName("social_post_id")
            .IsRequired();

        builder.Property(analysis => analysis.LifeEventType)
            .HasColumnName("life_event_type")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(analysis => analysis.Confidence)
            .HasColumnName("confidence")
            .HasColumnType("decimal(18, 10)")
            .IsRequired();

        builder.Property(analysis => analysis.Rationale)
            .HasColumnName("rationale")
            .HasMaxLength(4_000)
            .IsRequired();

        builder.Property(analysis => analysis.RelevantContext)
            .HasColumnName("relevant_context")
            .HasMaxLength(2_000)
            .IsRequired();

        builder.Property(analysis => analysis.AnalyzedAtUtc)
            .HasColumnName("analyzed_at_utc")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.HasIndex(analysis => analysis.SocialPostId);
        builder.HasIndex(analysis => analysis.LifeEventType);

        builder.HasMany<OutreachSuggestion>()
            .WithOne()
            .HasForeignKey(suggestion => suggestion.LifeEventAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
