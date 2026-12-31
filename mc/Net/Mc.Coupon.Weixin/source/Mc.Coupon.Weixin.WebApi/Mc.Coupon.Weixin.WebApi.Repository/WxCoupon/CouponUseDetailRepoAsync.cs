using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.WxCoupon
{
    public class CouponUseDetailRepoAsync : WxCouponBaseRepository_MongoAsync<CouponUseDetail, string>
    {
        /// <summary>
        /// 批量插入核销明细
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task BatchInsert(List<CouponUseDetail> entityList)
        {
            await base.InsertBatchAsync(entityList);
        }
        /// <summary>
        /// 批量删除批次下的核销明细（旧数据）
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task BatchDeleteByStock(string stockId, CouponTransactionType type)
        {
            var filter = Filter.Where(x => x.StockId == stockId && x.TransactionType == type);
            await base.DeleteManyAsync(filter);
        }
    }
}
