using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.MP.Repository.Shared
{
    /// <summary>
    /// 商户配置表-异步仓储
    /// </summary>
    [DependencyIoc(typeof(ShopConfigRepositoryAsync))]
    public class ShopConfigRepositoryAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.ShopConfig, long>
    {
        
    }
}
