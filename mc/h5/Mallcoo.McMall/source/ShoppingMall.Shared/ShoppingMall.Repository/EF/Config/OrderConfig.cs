using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class OrderConfig : EntityTypeConfiguration<Order>
    {
        public OrderConfig()
        {
            this.ToTable("order");
            //this.HasKey(r => r.ID);
            //this.Property(r => r.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            //this.Property(r => r.AppVersion).HasMaxLength(50);
            this.Property(r => r.City).HasMaxLength(100);
            //this.Property(r => r.Country).HasMaxLength(100);
            this.Property(r => r.Desc).HasMaxLength(255);
            this.Property(r => r.District).HasMaxLength(100);
            this.Property(r => r.ExpressComCode).HasMaxLength(255);
            this.Property(r => r.ExpressComName).HasMaxLength(255);
            this.Property(r => r.ExpressNumber).HasMaxLength(255);
            //this.Property(r => r.IMEI).HasMaxLength(100);
            this.Property(r => r.InvoiceContent).HasMaxLength(255);
            this.Property(r => r.InvoiceNO).HasMaxLength(255);
            this.Property(r => r.InvoiceTitle).HasMaxLength(1000);
            //this.Property(r => r.IP).HasMaxLength(128);//IPV6
            this.Property(r => r.OrderNo).HasMaxLength(50);//MM004610000246
            this.Property(r => r.OrderTradeNo).HasMaxLength(50);
            //this.Property(r => r.PhoneModel).HasMaxLength(100);
            //this.Property(r => r.PhoneSystemVersion).HasMaxLength(100);
            this.Property(r => r.Province).HasMaxLength(100);
            this.Property(r => r.ReceiveAddress).HasMaxLength(255);
            this.Property(r => r.Receiver).HasMaxLength(100);
            this.Property(r => r.ReceiverPhone).HasMaxLength(50);
            this.Property(r => r.SendAddress).HasMaxLength(255);
            this.Property(r => r.Updator).HasMaxLength(255);
            this.Property(r => r.UserRemark).HasMaxLength(255);
            this.Property(r => r.ZipCode).HasMaxLength(255);

            this.Property(r => r.IdentityName).HasMaxLength(50);
            this.Property(r => r.IdentityNo).HasMaxLength(18);

            //this.Ignore(r => r.OrderCollectID);
            //this.Ignore(r => r.RelatedOrderID);
            //this.Ignore(r => r.SaleAmount);
            //this.Ignore(r => r.DiscountAmount);
            //this.Ignore(r => r.TotalAmount);
            //this.Ignore(r => r.BackTotalAmount);
            //this.Ignore(r => r.TotalAmount2);
            //this.Ignore(r => r.TotalBonus);
            //this.Ignore(r => r.BackTotalBonus);
            //this.Ignore(r => r.TotalBonus2);
            //this.Ignore(r => r.CustomerMemo);
            //this.Ignore(r => r.SystemMemo);
            //this.Ignore(r => r.CouponNo);
            //this.Ignore(r => r.Extension);
            //this.Ignore(r => r.MallName);
            //this.Ignore(r => r.ShopName);
        }
    }
}
