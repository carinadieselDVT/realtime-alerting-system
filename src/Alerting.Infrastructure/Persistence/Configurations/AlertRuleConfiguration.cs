using Alerting.Domain.Entities;
using Alerting.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alerting.Infrastructure.Persistence.Configurations;

internal sealed class AlertRuleConfiguration : IEntityTypeConfiguration<AlertRule>
{
    public void Configure(EntityTypeBuilder<AlertRule> builder)
    {
        builder.ToTable("AlertRules");
        builder.HasKey(rule => rule.Id);

        builder.Property(rule => rule.Id)
            .ValueGeneratedNever();

        builder.Property(rule => rule.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(rule => rule.MetricType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(rule => rule.Operator)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(rule => rule.Severity)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(rule => rule.IsActive)
            .IsRequired();

        builder.Property(rule => rule.Threshold)
            .HasColumnName("Threshold")
            .IsRequired()
            .HasConversion(
                threshold => threshold.Value,
                value => Threshold.Create(value));

        builder.Property(rule => rule.SourceFilter)
            .HasColumnName("SourceFilter")
            .HasMaxLength(128)
            .HasConversion(
                sourceId => sourceId == null ? null : sourceId.Value,
                value => value == null ? null : SourceId.Create(value));

        builder.Ignore(rule => rule.DomainEvents);

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        builder.HasIndex(rule => rule.Name)
            .IsUnique();

        builder.HasIndex(rule => rule.IsActive);
        builder.HasIndex(rule => rule.MetricType);
    }
}
