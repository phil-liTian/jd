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
    public class RefundOrderItemConfig : IEntityTypeConfiguration<RefundOrderItem>
    {
        public RefundOrderItemConfig()
        {
          
        }

        public void Configure(EntityTypeBuilder<RefundOrderItem> builder)
        {
            builder.ToTable("refundorderitem");
            //builder.Property(o => o.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            builder.Property(o => o.OrderItemId).HasMaxLength(64);
            builder.Property(o => o.RefundOrderId).HasMaxLength(64);

            //throw new NotImplementedException();
        }
    }
}
