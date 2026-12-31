using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// banner配置
    /// </summary>
    [DependencyIoc(typeof(BannerConfigRepository))]
    public class BannerConfigRepository : CatCouponBaseRepositoryAsync_Mongo<BannerConfig, long>
    {
        /// <summary>
        /// 获取mall的Banner配置
        /// </summary>
        /// <returns></returns>
        public async Task<BannerConfig> GetMallBannerConfig(long mallId, MenuChannel source)
        {
            var filter = Filter.Eq(nameof(BannerConfig.MallId), mallId)
                & Filter.Eq(nameof(BannerConfig.Source), source);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 获取默认banner配置
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public async Task<BannerConfig> GetDefaultBannerConfig(MenuChannel source)
        {
            var filter = Filter.Eq(nameof(BannerConfig.MallId), 0)
               & Filter.Eq(nameof(BannerConfig.Source), source);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 设置例外数据
        /// </summary>
        /// <param name="source"></param>
        /// <param name="mallId"></param>
        /// <param name="isExcept"></param>
        /// <returns></returns>
        public async Task SetExceptMall(MenuChannel source, long mallId, bool isExcept)
        {
            var bannerConfig = await GetDefaultBannerConfig(source);
            if (isExcept && !bannerConfig.ExceptMallIds.Contains(mallId))//去除
            {
                bannerConfig.ExceptMallIds.Add(mallId);
                var filter = Filter.Eq(nameof(BannerConfig.ID), bannerConfig.ID);
                var update = Update.Set(nameof(BannerConfig.ExceptMallIds), bannerConfig.ExceptMallIds);
                await this.UpdateOneAsync(filter, update);
            }
            else if (!isExcept && bannerConfig.ExceptMallIds.Contains(mallId))
            {
                bannerConfig.ExceptMallIds.Remove(mallId);
                var filter = Filter.Eq(nameof(BannerConfig.ID), bannerConfig.ID);
                var update = Update.Set(nameof(BannerConfig.ExceptMallIds), bannerConfig.ExceptMallIds);
                await this.UpdateOneAsync(filter, update);
            }
        }
    }
}
