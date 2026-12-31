using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ReturnOrderConfig : EntityTypeConfiguration<ReturnOrder>
    {
        public ReturnOrderConfig()
        {
            this.ToTable("order_return");
            this.Property(r => r.Updator).HasMaxLength(128);
            this.Property(r => r.ReturnNote).HasMaxLength(255);
            this.Property(r => r.ReturnReason).HasMaxLength(255);
            this.Property(r => r.ShopName).HasMaxLength(255);
            this.Property(r => r.RejectReason).HasMaxLength(255);
        }
    }
}
