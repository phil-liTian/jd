using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.CouponCenter;
using Mc.Coupon.Weixin.Enum;
using Mc.Coupon.Weixin.Repository;

namespace Mc.Coupon.Weixin.WebApi.Repository.CouponCenter
{
    public class PutInCouponManageRepoAsync : CouponBaseRepository_MongoAsync<PutInCouponManage, long>
    {
        #region 通过券投放ID查询券投放数据
        /// <summary>
        /// 通过投放券ID查询券投放数据
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<PutInCouponManage>> GetAsync(List<long> idList)
        {
            var filter = Filter.And(
                Filter.In(nameof(PutInCouponManage.ID), idList),
                Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
            return await this.GetListAsync(filter);
        }
        #endregion

        #region 操作剩余库存

        /// <summary>
        /// 操作剩余库存
        /// </summary>
        /// <param name="picmID">投放券规则ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="storeCount">库存【正数加，负数减】</param>
        /// <returns></returns>
        public async Task<PutInCouponManage> OperatingStoreOverCount(long picmID, long mallID, int storeCount)
        {
            var filter = Filter.And(
                     Filter.Eq(nameof(PutInCouponManage.ID), picmID),
                     Filter.Eq(nameof(PutInCouponManage.MallID), mallID),
                     Filter.Eq(nameof(PutInCouponManage.State), State.Normal));
            if (storeCount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(PutInCouponManage.StoreOverGount), Math.Abs(storeCount)));
            }
            var update = Update.Inc(nameof(PutInCouponManage.StoreOverGount), storeCount);
            try
            {
                var result = await this.FindOneAndUpdateAsync(filter, update);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
           
            
           
        }

        #endregion
    }
}