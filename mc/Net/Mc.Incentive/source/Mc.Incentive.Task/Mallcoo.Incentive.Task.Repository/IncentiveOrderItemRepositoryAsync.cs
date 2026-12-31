using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository
{
    /// <summary>
    /// 订单子项表-异步仓储
    /// </summary>
    public class IncentiveOrderItemRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrderItem, long>
    {
        /// <summary>
        /// 根据订单ID获取其对应的所有订单子项集合
        /// </summary>
        /// <param name="orderID">OrderID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetList(long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            return await GetListAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据订单ID集合获取其对应的订单子项集合
        /// </summary>
        /// <param name="orderIDs">订单ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetListByOrderIDs(IEnumerable<long> orderIDs)
        {
            var filter = Filter.Where(x => orderIDs.Contains(x.OrderID));
            return await GetListAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 更新某个订单子项中的所有赠品发放情况
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateSend(IncentiveOrderItem entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.SendCouponList, entity.SendCouponList).Set(x => x.SendLotteryList, entity.SendLotteryList)
                .Set(x => x.SendScore, entity.SendScore);

            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新一条订单子项的积分发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendScore">积分赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendScore(long orderID, SendScore sendScore)
        {
            var filter = Filter.Where(x => x.OrderID == orderID && x.SendScore.ScoreNumber == sendScore.ScoreNumber && x.SendScore.SendState != Enum.SendStateType.SendSuccess);
            var update = Update.Set(x => x.SendScore.SendMsg, sendScore.SendMsg).Set(x => x.SendScore.SendState, sendScore.SendState)
                .Set(x => x.SendScore.SendTime, sendScore.SendTime);

            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新一条订单子项中指定的一条抽奖的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendLottery">抽奖赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendLottery(long orderID, SendLottery sendLottery)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.ElemMatch<SendLottery>(x => x.SendLotteryList, f => f.ID == sendLottery.ID),
                Filter.ElemMatch<SendLottery>(x => x.SendLotteryList, f => f.SendState != Enum.SendStateType.SendSuccess)
                );
            var updateFormat = "{0}.$.{1}";
            var update = Update.Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendMsg)), sendLottery.SendMsg)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendState)), sendLottery.SendState)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendLotteryList), nameof(SendLottery.SendTime)), sendLottery.SendTime);

            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更新一条子订单项中指定的一条卡券的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendCoupon">卡券赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendCoupon(long orderID, SendCoupon sendCoupon)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderID),
                Filter.ElemMatch<SendCoupon>(x => x.SendCouponList, f => f.ID == sendCoupon.ID),
                Filter.ElemMatch<SendCoupon>(x => x.SendCouponList, f => f.SendState == Enum.SendStateType.SendSuccess)
                );
            var updateFormat = "{0}.$.{1}";
            var update = Update.Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendMsg)), sendCoupon.SendMsg)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendState)), sendCoupon.SendState)
                .Set(string.Format(updateFormat, nameof(IncentiveOrderItem.SendCouponList), nameof(SendCoupon.SendTime)), sendCoupon.SendTime);

            await UpdateOneAsync(filter: filter, update: update);
        }





        #region 刷数据使用
        /// <summary>
        /// 获取一批数据（根据ID分页）
        /// </summary>
        /// <param name="maxID">最大ID</param>
        /// <param name="limit">每页条数</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> FlushGetPageByID(long maxID, int limit)
        {
            var filter = Filter.Where(x => x.ID > maxID);
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderID).Include(x => x.MallID);
            var sort = Sort.Ascending(x => x.ID);

            return await GetListAsync(filter, projection, sort, limit);
        }

        /// <summary>
        /// 补全指定数据的MallID
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task FlushComplementMallID(long id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.MallID, mallID);

            await UpdateOneAsync(filter, update);
        }

        #endregion
    }
}
