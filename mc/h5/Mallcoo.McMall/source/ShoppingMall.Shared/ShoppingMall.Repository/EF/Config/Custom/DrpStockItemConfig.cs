using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.Custom
{
    /// <summary>
    /// 经销商库存
    /// </summary>
    public class DrpStockItemConfig : EntityTypeConfiguration<DrpStockItem>
    {
        public DrpStockItemConfig()
        {
            this.ToTable("drp_stock_item");
        }
    }
}
