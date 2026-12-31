using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class CouponSuccessRepoAsync : WxCouponBaseRepository_MongoAsync<CouponSuccess, string>
    {
        /// <summary>
        /// 根据批次ID查询已核销的券数量
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<long> GetUsedCountByStockId(string stockId)
        {
            var filter = Filter.Where(x => x.StockID == stockId && x.Status == Enum.WxCoupon.WxCouponStatus.USED);
            return await CountAsync(filter);

        }
    }
}