using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 订单-异步仓储
    /// </summary>
    public class OrderRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<Order, long>
    {
        #region 根据订单编号获取一条对应的订单信息
        /// <summary>
        /// 根据订单编号获取一条对应的订单信息
        /// </summary>
        /// <param name="orderNo">订单编号</param>
        /// <returns></returns>
        public async Task<Order> GetByOrderNo(string orderNo)
        {
            return await base.GetAsync(x => x.OrderNo == orderNo && !x.Del && x.Status == 1
            && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes));
        }

        /// <summary>
        /// 根据订单编号获取一条对应的订单信息
        /// </summary>
        /// <param name="ID">订单ID</param>
        /// <returns></returns>
        public async Task<Order> GetByOrderId(long ID)
        {
            return await base.GetAsync(x => x.ID == ID && !x.Del && x.Status == 1
            && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes), readPreference: ReadPreference.PrimaryPreferred);
        }

        #endregion

        #region 订单支付完成
        /// <summary>
        /// 订单支付完成
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        public async Task Payed(Order order)
        {
            await base.UpdateOneAsync(x => x.ID == order.ID
            , x => x.Set(m => m.TransactionId, order.TransactionId).Set(m => m.OrderStatus, order.OrderStatus).Set(m => m.PaymentTime, order.PaymentTime)
            .Set(m => m.PayPrice, order.PayPrice).Set(m => m.CashType, order.CashType));
        }
        #endregion

        #region 获取指定用户的付费会员生命周期
        /// <summary>
        /// 获取指定用户的付费会员生命周期
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="grandTime">会员权益发放时间</param>
        /// <returns></returns>
        public async Task<List<Order>> GetUsefulLifeByTime(long mallID, long userID, DateTime grandTime)
        {
            return await base.GetListAsync(x => x.MallID == mallID && x.UserID == userID && x.Status == 1 && !x.Del && x.OrderStatus == Enum.OrderStatus.Payed
            && x.EnableTime <= grandTime && x.ExpireTime >= grandTime);
        }
        #endregion

        #region 批量关闭指定的待支付订单
        public async Task OrderExpire(long orderID, string comment)
        {
            await base.UpdateOneAsync(
                 x => x.ID == orderID
                      && x.OrderStatus == Enum.OrderStatus.Unpay
                      && !x.Del && x.Status == 1
                      && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
                 , x => x.Set(m => m.OrderStatus, OrderStatus.System_Close).
                     Set(m => m.UpdatorID, 0).
                     Set(m => m.Updator, comment).
                     Set(m => m.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        #region 根据用户[当前付费会员周期]内已开始或未开始的订单(续费订单)
        /// <summary>
        /// 根据用户[当前付费会员周期]内已开始或未开始的订单(续费订单)
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetListByUIDAndOrderTime(long mallID, long userID, DateTime memberPlusEnableTime)
        {
            OrderProcessStatus opStatus = OrderProcessStatus.Processed | OrderProcessStatus.Succes;
            return await base.GetListAsync(x => x.MallID == mallID
                                                && x.ExpireTime >= memberPlusEnableTime
                                                && x.UserID == userID
                                                && x.OrderProcessStatus == opStatus
                                                && x.Status == 1
                                                && !x.Del
                                                && x.OrderStatus == OrderStatus.Payed);
        }
        #endregion


        #region 关闭切换卡级时未失效订单
        /// <summary>
        /// 关闭切换卡级时未失效订单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task CloseInvalidOrder(long orderID, string comment)
        {
            await base.UpdateOneAsync(
                x => x.ID == orderID
                     && !x.Del && x.Status == 1
                     && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
                , x => x.Set(m => m.OrderStatus, OrderStatus.Invalid).
                    Set(m => m.UpdatorID, 0).
                    Set(m => m.Updator, comment).
                    Set(m => m.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        #region 退款回调处理（成功/失败）
        /// <summary>
        /// 退款回调处理（成功/失败）
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="refundState">退款状态</param>
        /// <returns></returns>
        public async Task Refund(long orderID, RefundState refundState)
        {
            var filter = Filter.Where(x => x.ID == orderID);
            var update = Update.Set(x => x.RefundState, refundState).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
