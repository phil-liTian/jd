using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public OrderItemConfig()
        {
            //ToTable("orderitem");
            //Property(o => o.ID).HasMaxLength(64).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //Property(o => o.OrderId).HasMaxLength(64);
            //Property(o => o.OrderPayNumber).HasMaxLength(64);
            //Property(o => o.UserName).HasMaxLength(64);
            //Property(o => o.NickName).HasMaxLength(64);
            //Property(o => o.UserMobile).HasMaxLength(32);
            //Property(o => o.RefundOrderId).HasMaxLength(64);
        }

        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("orderitem");
            builder.Property(o => o.ID).HasMaxLength(64);
            builder.Property(o => o.OrderId).HasMaxLength(64);
            builder.Property(o => o.OrderPayNumber).HasMaxLength(64);
            builder.Property(o => o.UserName).HasMaxLength(64);
            builder.Property(o => o.NickName).HasMaxLength(64);
            builder.Property(o => o.UserMobile).HasMaxLength(32);
            builder.Property(o => o.RefundOrderId).HasMaxLength(64);
            builder.Property(o => o.MallId).HasMaxLength(64);
        }
    }
}
