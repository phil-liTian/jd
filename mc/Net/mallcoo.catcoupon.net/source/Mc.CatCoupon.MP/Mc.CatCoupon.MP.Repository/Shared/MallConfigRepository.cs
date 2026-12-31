using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.MP.Repository.Shared
{
    /// <summary>
    /// 商场配置表-异步仓储
    /// </summary>
    [DependencyIoc(typeof(MallConfigRepositoryReaderAsync))]
    public class MallConfigRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
    }
}
