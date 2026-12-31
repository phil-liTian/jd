using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.MP.Repository
{
    [DependencyIoc(typeof(CatCouponConfigRespository))]
    public class CatCouponConfigRespository : CatCouponBaseRepositoryAsync_Mongo<CatCouponConfig, string>
    {
        /// <summary>
        /// 获取配置的长效二维码有效天数
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<int> GetValiday(long mallId)
        {
            var validays = 1;
            var catConfig = await Get(mallID: mallId);
            if (catConfig != null)
            {
                validays = catConfig.LongDayQRCode;
            }
            return validays;
        }

        public async Task<CatCouponConfig> Get(long mallID)
        {
            return await this.GetAsync(p => p.MallID == mallID);
        }

        /// <summary>
        /// 通过商场ID修改长效二维码天数
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="days">长效二维码天数</param>
        /// <returns></returns>
        public async Task ModifyQrCodeTime(long mallID, int days)
        {
            var filter = Filter.Eq(nameof(CatCouponConfig.MallID), mallID);
            var update = Update.Set(nameof(CatCouponConfig.LongDayQRCode), days);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        public async Task AddQrCodeTime(CatCouponConfig entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
