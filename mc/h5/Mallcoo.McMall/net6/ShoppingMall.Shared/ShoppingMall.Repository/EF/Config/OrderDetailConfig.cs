using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class OrderDetailConfig : EntityTypeConfiguration<OrderDetail>
    {
        public OrderDetailConfig()
        {
            this.ToTable("order_detail");
            //this.HasKey(r => r.ID);
            //this.Property(r => r.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            this.Property(r => r.ClientRemark).HasMaxLength(null);
            this.Property(r => r.ProductName).HasMaxLength(100);
            this.Property(r => r.ProductSpecCode).HasMaxLength(100);
            this.Property(r => r.OrderNo).HasMaxLength(50);
            this.Property(r => r.OrderTradeNo).HasMaxLength(50);
            this.Property(r => r.PropertyNames).HasMaxLength(100);
            this.Property(r => r.PropertyValueIds).HasMaxLength(100);
            this.Property(r => r.PropertyValueNames).HasMaxLength(100);
            this.Property(r => r.Updator).HasMaxLength(50);
            this.Property(r => r.VipCode).HasMaxLength(50);
            this.Property(r => r.ProductCode).HasMaxLength(50);            

            //this.Ignore(r => r.OrderCollectID);
            //this.Ignore(r => r.ItemID);
            //this.Ignore(r => r.AttributeValueIds);
            //this.Ignore(r => r.AttributeValueNames);
            //this.Ignore(r => r.Bonus);
            //this.Ignore(r => r.DiscountAmount);
            //this.Ignore(r => r.SubTotalBonus);
            //this.Ignore(r => r.BackBonus);
            //this.Ignore(r => r.SubTotalBonus2);
            //this.Ignore(r => r.ReturnReason);
            //this.Ignore(r => r.Desc);
            
        }
    }
}
