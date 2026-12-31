using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.API.Repository
{
    [DependencyIoc(typeof(CatMallMiniAppConfigRepository))]
    public class CatMallMiniAppConfigRepository : CatCouponBaseRepositoryAsync_Mongo<CatMallMiniAppConfig, long>
    {
        /// <summary>
        /// 新增商场MediaId的配置信息
        /// </summary>
        /// <param name="config">配置</param>
        /// <returns></returns>
        public async Task Add(CatMallMiniAppConfig config)
        {
            await InsertAsync(config);
        }

        /// <summary>
        /// 获取商场关于MediaId的配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<CatMallMiniAppConfig> Get(long mallID)
        {
            return await this.GetAsync(p => p.MallID == mallID);
        }

        /// <summary>
        /// 修改商场AppId
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<CatMallMiniAppConfig> UpdateAppId(long id, long mallId, string appId)
        {
            var filter = Filter.Eq(nameof(CatMallMiniAppConfig.ID), id) & Filter.Eq(nameof(CatMallMiniAppConfig.MallID), mallId);
            var update = Update.Set(nameof(CatMallMiniAppConfig.MiniProgrameAppId), appId).Set(nameof(CatMallMiniAppConfig.AppIdUpdateTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
    }
}
