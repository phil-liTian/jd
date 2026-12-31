using Mc.CardVoucher.Entity.CouponSettlement;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.CouponSettlement
{
    /// <summary>
    /// 券明细结算信息补全任务表 仓储
    /// </summary>
    public class CouponInfoCompleteTaskRepository : CouponSettlement_ExtBaseRepository_Mongo<CouponInfoCompleteTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(CouponInfoCompleteTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 新增一批数据
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponInfoCompleteTask> entityList)
        {
            await InsertBatchAsync(entityList);
        }
    }
}
