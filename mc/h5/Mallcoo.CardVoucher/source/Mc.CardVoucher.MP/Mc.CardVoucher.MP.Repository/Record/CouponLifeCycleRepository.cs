using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券生命周期表-异步仓储
    /// </summary>
    public class CouponLifeCycleRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponLifeCycle, string>
    {
        #region 批量新增券生命周期
        /// <summary>
        /// 批量新增券生命周期
        /// </summary>
        /// <param name="couponLifeCycleList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponLifeCycle> couponLifeCycleList)
        {
            await InsertBatchAsync(couponLifeCycleList);
        }
        #endregion

        #region 获取指定券指定操作类型的最新一条生命周期
        /// <summary>
        /// 获取指定券指定操作类型的最新一条生命周期
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="cviID">券ID</param>
        /// <param name="changeType">变更类型</param>
        /// <returns></returns>
        public async Task<CouponLifeCycle> GetLatestByCouponChange(long mallID, long shopID, long cvrID
            , long cviID, CouponChangeType changeType)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID && x.CardVoucherRuleID == cvrID
            && x.CardVoucherInfoID == cviID && x.ChangeType == changeType);
            var sort = Sort.Descending(x => x.ChangeTime);

            return await GetAsync(filter: filter, sort: sort);
        }
        #endregion
    }
}
