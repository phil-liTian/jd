using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class RefundOrderConfig : IEntityTypeConfiguration<RefundOrder>
    {
        public RefundOrderConfig()
        {
            //ToTable("refundorder");
            //Property(o => o.ID).HasMaxLength(64).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //Property(o => o.OrderId).HasMaxLength(64);
            //Property(o => o.OrderPayNumber).HasMaxLength(64);
            //Property(o => o.RefundNumber).HasMaxLength(64);
            //Property(o => o.UserName).HasMaxLength(64);
            //Property(o => o.NickName).HasMaxLength(64);
            //Property(o => o.UserMobile).HasMaxLength(32);
            //Property(o => o.AuditUser).HasMaxLength(64);
            //Property(o => o.AuditRemark).HasMaxLength(256);
            //Property(o => o.RefundReason).HasMaxLength(256);
            //Property(o => o.TuanName).HasMaxLength(256);
        }

        public void Configure(EntityTypeBuilder<RefundOrder> builder)
        {
            builder.ToTable("refundorder");
            builder.Property(o => o.ID).HasMaxLength(64);
            builder.Property(o => o.OrderId).HasMaxLength(64);
            builder.Property(o => o.OrderPayNumber).HasMaxLength(64);
            builder.Property(o => o.RefundNumber).HasMaxLength(64);
            builder.Property(o => o.UserName).HasMaxLength(64);
            builder.Property(o => o.NickName).HasMaxLength(64);
            builder.Property(o => o.UserMobile).HasMaxLength(32);
            builder.Property(o => o.AuditUser).HasMaxLength(64);
            builder.Property(o => o.AuditRemark).HasMaxLength(256);
            builder.Property(o => o.RefundReason).HasMaxLength(256);
            builder.Property(o => o.TuanName).HasMaxLength(256);
        }
    }
}
