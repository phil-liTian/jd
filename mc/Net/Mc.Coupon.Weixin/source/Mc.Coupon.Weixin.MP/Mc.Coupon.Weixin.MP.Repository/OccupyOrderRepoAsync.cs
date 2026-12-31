using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;

namespace Mc.Coupon.Weixin.MP.Repository
{
    public class OccupyOrderRepoAsync : WxCouponBaseRepository_MongoAsync<OccupyOrder, long>
    {
        /// <summary>
        /// 批次对应的清结算订单绑定商场并分组
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<bool> BindMall(long ruleId, long mallId, long userId, string userName)
        {
            try
            {
                var filter = Filter.Eq(x => x.Rule_Id, ruleId);
                var update = Update
                    .Set(x => x.MallID, mallId)
                    .Set(x => x.OrderGroupNo, ruleId.ToString() + '_' + mallId.ToString())
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.UpdatorID, userId)
                    .Set(x => x.Updator, userName);
                await UpdateManyAsync(filter, update);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取当前券批次所有的清结算订单
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task<List<OccupyOrder>> GetOrderByRuleId(long ruleId)
        {
            var filter = Filter.Eq(x => x.Rule_Id, ruleId);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 预占用成功更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async Task PreSuccessOne(long id, long userId, string userName)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.OccupyStatus, OccupyStatus.PreSuccess)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, userName)
                .Set(x => x.UpdatorID, userId);
            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 失败更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task FailedOne(long id, long userId, string userName)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.OccupyStatus, OccupyStatus.Failed)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, userName)
                .Set(x => x.UpdatorID, userId);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}