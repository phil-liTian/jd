using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.WxCoupon
{
    /// <summary>
    /// 券核销通知任务
    /// </summary>
    public class UseNoticeTaskRepoAsync : WxCouponBaseRepository_MongoAsync<UseNoticeTask, string>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(UseNoticeTask entity)
        {
            await InsertAsync(entity);
        }
    }
}
