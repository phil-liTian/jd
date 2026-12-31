using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Repository
{
    /// <summary>
    /// 券核销结果通知三方配置仓储
    /// </summary>
    public class UseNoticeConfigRepoAsync : WxCouponBaseRepository_MongoAsync<UseNoticeConfig, long>
    {
        /// <summary>
        /// 获取所有可用的通知配置
        /// </summary>
        /// <returns></returns>
        public async Task<List<UseNoticeConfig>> GetAllConfig()
        {
            var filter = Filter.Where(x => !x.Del);

            return await GetListAsync(filter);
        }
    }
}
