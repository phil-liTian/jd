using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class OrderTradeConfig : EntityTypeConfiguration<OrderTrade>
    {
        public OrderTradeConfig()
        {
            this.ToTable("order_trade");
            //this.HasKey(r => r.ID);
            //this.Property(r => r.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            this.Property(r => r.PaymentTradeNo).HasMaxLength(100);
            this.Property(r => r.OrderTradeNo).HasMaxLength(100);
            this.Property(r => r.Updator).HasMaxLength(100);
            this.Property(r => r.Desc).HasMaxLength(null);
        }
    }
}
