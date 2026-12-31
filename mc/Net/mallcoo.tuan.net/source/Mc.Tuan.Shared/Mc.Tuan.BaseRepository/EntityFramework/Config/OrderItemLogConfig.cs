using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class OrderItemLogConfig : IEntityTypeConfiguration<OrderItemLog>
    {
        public OrderItemLogConfig()
        {
            //ToTable("orderitemlog");
            //Property(o => o.ID).HasMaxLength(64).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //Property(o => o.OrderId).HasMaxLength(64);
            //Property(o => o.OrderItemId).HasMaxLength(64);
            //Property(o => o.Content).HasMaxLength(256);
            //Property(o => o.OldRefundOrderId).HasMaxLength(64);
            //Property(o => o.NewRefundOrderId).HasMaxLength(64);
            //Property(o => o.OldPayNumber).HasMaxLength(64);
            //Property(o => o.NewPayNumber).HasMaxLength(64);
        }

        public void Configure(EntityTypeBuilder<OrderItemLog> builder)
        {
            builder.ToTable("orderitemlog");
            builder.Property(o => o.ID).HasMaxLength(64);
            builder.Property(o => o.OrderId).HasMaxLength(64);
            builder.Property(o => o.OrderItemId).HasMaxLength(64);
            builder.Property(o => o.Content).HasMaxLength(256);
            builder.Property(o => o.OldRefundOrderId).HasMaxLength(64);
            builder.Property(o => o.NewRefundOrderId).HasMaxLength(64);
            builder.Property(o => o.OldPayNumber).HasMaxLength(64);
            builder.Property(o => o.NewPayNumber).HasMaxLength(64);
        }
    }
}
