using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    /// <summary>
    /// 商品投放渠道表
    /// </summary>
    public class ProductDeliveryChannelsConfig : EntityTypeConfiguration<ProductDeliveryChannels>
    {
        public ProductDeliveryChannelsConfig()
        {
            this.ToTable("product_delivery_channels");
        }
    }
}
