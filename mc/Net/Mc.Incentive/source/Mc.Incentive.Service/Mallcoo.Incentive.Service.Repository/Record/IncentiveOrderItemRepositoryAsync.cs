using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.Record
{
    /// <summary>
    /// 订单子项表-异步仓储
    /// </summary>
    public class IncentiveOrderItemRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrderItem, long>
    {
        /// <summary>
        /// 根据赠品ID获取需要发送的赠品实体
        /// </summary>
        /// <param name="orderID">满赠参与订单主ID</param>
        /// <param name="sendID">赠品ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrderItem> GetScore(long orderID, string sendID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID && x.SendScore.ScoreNumber == sendID);
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 根据赠品ID获取需要发送的赠品实体
        /// </summary>
        /// <param name="orderID">满赠参与订单主ID</param>
        /// <param name="sendID">赠品ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrderItem> GetLottery(long orderID, string sendID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.Eq(nameof(IncentiveOrderItem.SendLotteryList) + "." + nameof(SendLottery.ID), sendID)
                );
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 根据赠品ID获取需要发送的赠品实体
        /// </summary>
        /// <param name="orderID">满赠参与订单主ID</param>
        /// <param name="sendID">赠品ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrderItem> GetCoupon(long orderID, string sendID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.Eq(nameof(IncentiveOrderItem.SendCouponList) + "." + nameof(SendCoupon.ID), sendID)
                );
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 根据订单ID获取其对应的所有订单子项集合
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetListByOrderID(long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            return await GetListAsync(filter: filter);
        }

        /// <summary>
        /// 更新一条订单子项的积分发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendScore">积分赠品实体</param>
        /// <returns></returns>
        public async Task UpdateBySendScore(long orderID, SendScore sendScore)
        {
            var filter = Filter.Where(x => x.OrderID == orderID && x.SendScore.ScoreNumber == sendScore.ScoreNumber);
            var update = Update.Set(x => x.SendScore.SendMsg, sendScore.SendMsg).Set(x => x.SendScore.SendState, sendScore.SendState)
                .Set(x => x.SendScore.SendTime, sendScore.SendTime);

            await FindOneAndUpdateAsync(filter: filter, update: update, writeConcern: WriteConcern.Acknowledged);
            //await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新一条订单子项中指定的一条抽奖的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendLottery">抽奖赠品实体</param>
        /// <returns></returns>
        public async Task UpdateBySendLottery(long orderID, SendLottery sendLottery)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.ElemMatch<SendLottery>(x => x.SendLotteryList, f => f.ID == sendLottery.ID)
                );
            var updateFormat = "{0}.$.{1}";
            var update = Update.Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendMsg)), sendLottery.SendMsg)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendState)), sendLottery.SendState)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendTime)), sendLottery.SendTime);
            await FindOneAndUpdateAsync(filter: filter, update: update, writeConcern: WriteConcern.Acknowledged);
            //await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新一条子订单项中指定的一条卡券的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendCoupon">卡券赠品实体</param>
        /// <returns></returns>
        public async Task UpdateBySendCoupon(long orderID, SendCoupon sendCoupon)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.ElemMatch<SendCoupon>(x => x.SendCouponList, f => f.ID == sendCoupon.ID)
                );
            var updateFormat = "{0}.$.{1}";
            var update = Update.Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendMsg)), sendCoupon.SendMsg)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendState)), sendCoupon.SendState)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.CVIID)), sendCoupon.CVIID)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendTime)), sendCoupon.SendTime);
            await FindOneAndUpdateAsync(filter: filter, update: update,writeConcern:WriteConcern.Acknowledged);
            //await UpdateOneAsync(filter: filter, update: update);
        }

        #region { 批量新增订单子项 }
        
        /// <summary>
        /// 批量新增订单子项
        /// </summary>
        /// <param name="itemList">订单子项实体集合</param>
        /// <returns></returns>
        public async Task<bool> InsertMany(List<IncentiveOrderItem> itemList)
        {
            var itemCreateOK = false;
            if (itemList == null || !itemList.Any())
            {
                return itemCreateOK;
            }
            try
            {
                await InsertBatchAsync(itemList, WriteConcern.Acknowledged);
                itemCreateOK = true;
            }
            catch (Exception ex)
            {
                itemCreateOK = false;
            }
            return itemCreateOK;
        }

        #endregion
    }
}
