using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;

namespace Mc.Coupon.Weixin.WebApi.Repository.WxCoupon
{
    public class OccupyOrderRepoAsync : WxCouponBaseRepository_MongoAsync<OccupyOrder, long>
    {
        /// <summary>
        /// 成功更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async Task SuccessOne(OccupyOrder o)
        {
            o.OccupyStatus = OccupyStatus.Success;
            o.UpdateTime = DateTime.Now;
            o.Updator = "SettlementCheck";
            o.UpdatorID = 0;
            await UpdateOneAsync(Filter.Eq(x => x.ID, o.ID), o);
        }

        /// <summary>
        /// 成功更新状态(分组订单调用)
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async Task SuccessMany(List<OccupyOrder> orders)
        {
            orders.ForEach(async o =>
             {
                 o.OccupyStatus = OccupyStatus.Success;
                 o.UpdateTime = DateTime.Now;
                 o.Updator = "SettlementCheck";
                 o.UpdatorID = 0;
                 await UpdateOneAsync(Filter.Eq(x => x.ID, o.ID), o);
             });
        }
        /// <summary>
        /// 订单编号查询一个订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<OccupyOrder> GetOrder(long mallId, string orderNo)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.OrderNo == orderNo);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 订单分组编号查询一组订单
        /// </summary>
        /// <param name="orderGroupNo"></param>
        /// <returns></returns>
        public async Task<List<OccupyOrder>> GetOrderGroupList(string orderGroupNo)
        {
            var filter = Filter.Where(x => x.OrderGroupNo == orderGroupNo);
            return await GetListAsync(filter);
        }
    }
}