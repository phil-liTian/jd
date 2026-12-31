using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Job.Repository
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
    }
}
