using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class RefundOrderLogConfig : IEntityTypeConfiguration<RefundOrderLog>
    {
        public RefundOrderLogConfig()
        {
            //ToTable("refundorderlog");
            //Property(o => o.ID).HasMaxLength(64).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //Property(o => o.RefundOrderId).HasMaxLength(64);
            //Property(o => o.Content).HasMaxLength(256);
        }

        public void Configure(EntityTypeBuilder<RefundOrderLog> builder)
        {
            builder.ToTable("refundorderlog");
            builder.Property(o => o.ID).HasMaxLength(64);
            builder.Property(o => o.RefundOrderId).HasMaxLength(64);
            builder.Property(o => o.Content).HasMaxLength(256);
        }
    }
}
