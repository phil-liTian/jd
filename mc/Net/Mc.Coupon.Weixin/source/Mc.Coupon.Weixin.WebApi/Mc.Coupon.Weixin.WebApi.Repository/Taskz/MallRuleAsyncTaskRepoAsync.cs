using Mc.Coupon.Weixin.Entity.Taskz;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.Taskz
{
    /// <summary>
    /// 商场券模板更新任务 异步仓储
    /// </summary>
    public class MallRuleAsyncTaskRepoAsync : WxCouponBaseRepository_MongoAsync<MallRuleAsyncTask, string>
    {
        /// <summary>
        /// 新增一条指定任务
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(MallRuleAsyncTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取指定商场的任务是否存在
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<bool> ExistsByMall(long mallID)
        {
            return await ExistsAsync(x => x.MallID == mallID);
        }
    }
}
