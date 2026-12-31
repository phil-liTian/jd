using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.API.Repository.MPPut
{
    /// <summary>
    /// 后台发券模板表-异步仓储
    /// </summary>
    public class MPPutInCouponRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<MPPutInCouponRule, long>
    {
        /// <summary>
        /// 根据ID获取其对应的后台发券任务
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<MPPutInCouponRule> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.ExceptionCount).Include(x => x.FailCount)
                .Include(x => x.SuccessCount).Include(x => x.PutInState);
            return await GetAsync(filter: filter, projection: projection);
        }
    }
}
