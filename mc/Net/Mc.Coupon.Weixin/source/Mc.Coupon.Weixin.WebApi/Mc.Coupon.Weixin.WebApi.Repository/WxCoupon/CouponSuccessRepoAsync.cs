using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.WxCoupon
{
    public class CouponSuccessRepoAsync : WxCouponBaseRepository_MongoAsync<CouponSuccess, string>
    {
        /// <summary>
        /// 获取存储的券信息
        /// </summary>
        /// <param name="couponId"></param>
        /// <returns></returns>
        public async Task<CouponSuccess> GetByCouponID(string couponId)
        {
            return await this.GetAsync(Filter.Where(x => x.CouponId == couponId));
        }
        /// <summary>
        /// 更新本地存储的券核销信息
        /// </summary>
        /// <param name="couponId"></param>
        /// <returns></returns>
        public async Task UpdateByCouponId(string couponId, CouponSuccess detail)
        {
            var filter = Filter.Eq(x => x.CouponId, couponId);
            var update = Update.Set(x => x.IsConsume, detail.IsConsume)
                .Set(x => x.ConsumeTime, detail.ConsumeTime)
                .Set(x => x.ConsumeTransactionId, detail.ConsumeTransactionId)
                .Set(x => x.Status, detail.Status)
                .Set(x => x.IsSettlement, detail.IsSettlement)
                .Set(x => x.SettlementTime, detail.SettlementTime);
            await UpdateOneAsync(filter, update);
        }

        public async Task<List<CouponSuccess>> GetRepairData(DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Gte(x => x.ConsumeTime, startTime);
            filter &= Filter.Lte(x => x.ConsumeTime, endTime);
            return await GetListAsync(filter);
        }
    }
}
