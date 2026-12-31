using EntityFramework.Repository;
using ShoppingMall.Entity;
using System.Data.Entity;

namespace ShoppingMall.Service.Repository.EF
{
    /// <summary>
    /// 商品投放渠道(支持同个商品投放多个渠道，但当前产品设计一个商品仅投放一个渠道)
    /// 代码逻辑上暂时按照产品设计处理
    /// </summary>
    public class ProductDeliveryChannelsRepository : EFRepository<ProductDeliveryChannels, long>
    {
        public ProductDeliveryChannelsRepository(DbContext context)
            : base(context)
        {

        }
    }
}
