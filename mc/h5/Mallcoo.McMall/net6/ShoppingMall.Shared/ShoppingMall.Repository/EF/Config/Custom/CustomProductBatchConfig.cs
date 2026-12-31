using ShoppingMall.Entity.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.Custom
{

    /// <summary>
    /// 商品批次相关
    /// </summary>
    public class CustomProductBatchConfig : EntityTypeConfiguration<CustomProductBatch>
    {
        public CustomProductBatchConfig()
        {
            this.ToTable("product_batch");
        }
    }
}
