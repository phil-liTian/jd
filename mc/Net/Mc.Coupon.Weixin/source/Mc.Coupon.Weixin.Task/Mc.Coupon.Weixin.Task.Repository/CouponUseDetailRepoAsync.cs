using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class CouponUseDetailRepoAsync : WxCouponBaseRepository_MongoAsync<CouponUseDetail, string>
    {
        /// <summary>
        /// 获取当前批次下所有待处理的明细数据
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<CouponUseDetail>> GetListByStockId(string stockId)
        {
            var filter = Filter.Where(x => x.StockId == stockId && x.SettlementExecuteStatus == ExecuteStatus.None);
            var sort = Sort.Ascending(x => x.TransactionTime);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 更新处理状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateExcuteStatus(string id, ExecuteStatus status)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.SettlementExecuteStatus, status);
            await UpdateOneAsync(filter, update);
        }
    }
}
