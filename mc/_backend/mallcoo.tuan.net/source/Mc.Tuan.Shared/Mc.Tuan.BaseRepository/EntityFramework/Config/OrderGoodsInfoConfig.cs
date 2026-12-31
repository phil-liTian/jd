using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class OrderGoodsInfoConfig : IEntityTypeConfiguration<OrderGoodsInfo>
    {
        public OrderGoodsInfoConfig()
        {
            //ToTable("ordergoodsinfo");
            //Property(o => o.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            //Property(o => o.OrderItemId).HasMaxLength(64);
            //Property(o => o.CouponName).HasMaxLength(256);
        }

        public void Configure(EntityTypeBuilder<OrderGoodsInfo> builder)
        {
            builder.ToTable("ordergoodsinfo");
            builder.Property(o => o.ID);
            builder.Property(o => o.OrderItemId).HasMaxLength(64);
            builder.Property(o => o.CouponName).HasMaxLength(256);

            builder.Ignore(p=>p.Extended);
        }
    }
}
