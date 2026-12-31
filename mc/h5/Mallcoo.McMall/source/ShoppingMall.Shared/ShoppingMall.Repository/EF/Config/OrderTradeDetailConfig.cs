using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class OrderTradeDetailConfig : EntityTypeConfiguration<OrderTradeDetail>
    {
        public OrderTradeDetailConfig()
        {
            this.ToTable("order_trade_detail");
        }
    }
}
