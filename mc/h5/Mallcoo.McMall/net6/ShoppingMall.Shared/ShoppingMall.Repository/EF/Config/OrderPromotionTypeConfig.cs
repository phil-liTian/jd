using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class OrderPromotionTypeConfig : EntityTypeConfiguration<OrderPromotionType>
    {
        public OrderPromotionTypeConfig()
        {
            this.ToTable("order_promotion_type");
        }
    }
}
