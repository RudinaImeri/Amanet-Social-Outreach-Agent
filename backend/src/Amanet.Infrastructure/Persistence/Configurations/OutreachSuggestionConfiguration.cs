using Amanet.Domain.Outreach;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Amanet.Infrastructure.Persistence.Configurations;

internal sealed class OutreachSuggestionConfiguration : IEntityTypeConfiguration<OutreachSuggestion>
{
    public void Configure(EntityTypeBuilder<OutreachSuggestion> builder)
    {
        builder.ToTable("outreach_suggestions");
        builder.HasKey(suggestion => suggestion.Id);

        builder.Property(suggestion => suggestion.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(suggestion => suggestion.LifeEventAnalysisId)
            .HasColumnName("life_event_analysis_id")
            .IsRequired();

        builder.Property(suggestion => suggestion.SuggestedMessage)
            .HasColumnName("suggested_message")
            .HasMaxLength(5_000)
            .IsRequired();

        builder.Property(suggestion => suggestion.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(suggestion => suggestion.ReviewedMessage)
            .HasColumnName("reviewed_message")
            .HasMaxLength(5_000);

        builder.Property(suggestion => suggestion.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(suggestion => suggestion.ReviewedAtUtc)
            .HasColumnName("reviewed_at_utc")
            .HasColumnType("datetimeoffset");

        builder.HasIndex(suggestion => suggestion.LifeEventAnalysisId);
        builder.HasIndex(suggestion => suggestion.Status);
        builder.HasIndex(suggestion => suggestion.CreatedAtUtc);
    }
}
