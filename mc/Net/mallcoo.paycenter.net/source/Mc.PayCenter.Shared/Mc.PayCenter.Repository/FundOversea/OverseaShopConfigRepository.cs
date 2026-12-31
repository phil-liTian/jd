using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(OverseaShopConfigRepository))]
    public class OverseaShopConfigRepository : BaseRepositoryAsync<OverseaShopConfig, long>
    {

        /// <summary>
        /// 获取境外商户基础信息配置
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<OverseaShopConfig> GetConfigByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.MchId == mchId);
            return await GetAsync(filter,readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
