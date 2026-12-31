using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 订单-异步仓储
    /// </summary>
    public class OrderRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<Order, long>
    {
        /// <summary>
        /// 新增订单数据
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        public async Task Add(Order order)
        {
            await base.InsertAsync(order);
        }

        #region 获取指定用户待支付的订单
        /// <summary>
        /// 获取指定用户待支付的订单
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户UID</param>
        /// <returns></returns>
        public async Task<Order> GetExistUnPay(long mallID, long userID)
        {
            OrderProcessStatus orderProcess = (OrderProcessStatus.Processed | OrderProcessStatus.Succes);
            //当前商场下的指定用户、待支付、生成成功、状态正常且未删除
            return await base.GetAsync(x => x.MallID == mallID && x.UserID == userID && x.OrderStatus == OrderStatus.Unpay
            && x.OrderProcessStatus == orderProcess && !x.Del && x.Status == 1
            , m => new { m.ID, m.MallID, m.OrderNo, m.PayOrderId, m.EnableTime, m.ExpireTime, m.OrderStatus, m.UserID, m.NickName }, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 完成创建订单流程
        /// <summary>
        /// 完成订单创建流程
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        public async Task OrderComplete(Order order)
        {
            await base.UpdateOneAsync(x => x.ID == order.ID
            , x => x.Set(m => m.OrderProcessStatus, order.OrderProcessStatus).Set(m => m.PayOrderId, order.PayOrderId));
        }
        #endregion

        #region 关闭兑换码兑换失败订单
        /// <summary>
        /// 关闭兑换码兑换失败订单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task OrderClose(long orderID, string comment)
        {
            await base.UpdateOneAsync(
                x => x.ID == orderID
                     && x.BuyTheWayType == Enum.BuyTheWayType.CDKey
                     && !x.Del && x.Status == 1
                     && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes)
                , x => x.Set(m => m.OrderStatus, OrderStatus.System_Close).
                    Set(m => m.UpdatorID, 0).
                    Set(m => m.Updator, comment).
                    Set(m => m.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        #region 根据订单编号获取订单信息
        /// <summary>
        /// 根据订单编号获取订单信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderNo">订单编号</param>
        /// <returns></returns>
        public async Task<Order> GetByOrderNo(long mallID, string orderNo)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.OrderNo == orderNo && !x.Del && x.Status == 1
            && x.OrderProcessStatus == (OrderProcessStatus.Processed | OrderProcessStatus.Succes));
        }
        #endregion

        #region 获取用户下的当前订单信息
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
    }
}
