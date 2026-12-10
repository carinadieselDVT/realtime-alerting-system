using Alerting.Domain.Entities;
using Alerting.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alerting.Infrastructure.Persistence.Configurations;

internal sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");
        builder.HasKey(alert => alert.Id);

        builder.Property(alert => alert.Id)
            .ValueGeneratedNever();

        builder.Property(alert => alert.AlertRuleId)
            .IsRequired();

        builder.Property(alert => alert.MetricType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(alert => alert.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(alert => alert.Severity)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(alert => alert.TriggeredAt)
            .IsRequired();

        builder.Property(alert => alert.AcknowledgedBy)
            .HasMaxLength(256);

        builder.Property(alert => alert.SourceId)
            .HasColumnName("SourceId")
            .HasMaxLength(128)
            .IsRequired()
            .HasConversion(
                sourceId => sourceId.Value,
                value => SourceId.Create(value));

        builder.Property(alert => alert.TriggeredValue)
            .HasColumnName("TriggeredValue")
            .IsRequired()
            .HasConversion(
                metricValue => metricValue.Value,
                value => MetricValue.Create(value));

        builder.Property(alert => alert.Threshold)
            .HasColumnName("Threshold")
            .IsRequired()
            .HasConversion(
                threshold => threshold.Value,
                value => Threshold.Create(value));

        builder.Ignore(alert => alert.DomainEvents);

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        builder.HasIndex("AlertRuleId", "SourceId")
            .IsUnique()
            .HasDatabaseName("UX_Alerts_OpenRuleSource")
            .HasFilter("[Status] = 'Open'");

        builder.HasIndex(alert => alert.Status);
        builder.HasIndex(alert => alert.Severity);
        builder.HasIndex(alert => alert.TriggeredAt);
    }
}
