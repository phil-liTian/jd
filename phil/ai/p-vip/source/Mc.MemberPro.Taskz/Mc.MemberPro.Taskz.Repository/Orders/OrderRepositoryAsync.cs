using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 订单-异步仓储
    /// </summary>
    public class OrderRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<Order, long>
    {
        /// <summary>
        /// 根据ID获取对应订单
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<Order> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id && !x.Del);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 作废指定订单
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<Order> Invalid(long id, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && !x.Del);
            var update = Update.Set(x => x.OrderStatus, OrderStatus.Invalid)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task Fail(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.RefundState != RefundState.Success);
            var update = Update.Set(x => x.RefundState, RefundState.Fail).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 自动驳回审核
        /// </summary>
        /// <param name="id">退单编号</param>
        /// <returns></returns>
        public async Task<Order> RejectAudit(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.AuditState, AuditState.Reject).Set(x => x.RefundState, RefundState.Fail)
                .Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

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

        /// <summary>
        /// 根据主键ID集合获取其对应的实体集合
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<Order>> GetListByIDs(List<long> ids)
        {
            return await base.GetListAsync(x => ids.Contains(x.ID));
        }

        #region 根据用户[当前付费会员周期]内已开始或未开始的订单(续费订单)

        /// <summary>
        /// 根据用户最后两条订单
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<Order> GetLastOrder(long mallID, long userID, MemberPlusOperateType operateType)
        {
            OrderProcessStatus opStatus = OrderProcessStatus.Processed | OrderProcessStatus.Succes;
            //var filter = Filter.And();
            var filter = Filter.And(
                Filter.Eq(nameof(Order.MallID), mallID),
                Filter.Eq(nameof(Order.UserID), userID),
                Filter.Eq(nameof(Order.OrderProcessStatus), opStatus),
                Filter.Eq(nameof(Order.Status), 1),
                Filter.Eq(nameof(Order.Del), false),
                Filter.Eq(nameof(Order.OrderStatus), GetOrderStatusByOperateType(operateType)));

            return await base.GetAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 根据操作类别获取对应的订单状态
        /// </summary>
        /// <param name="operateType">操作类别</param>
        /// <returns></returns>
        private OrderStatus GetOrderStatusByOperateType(MemberPlusOperateType operateType)
        {
            if (operateType != MemberPlusOperateType.LostEffect)
            {
                return OrderStatus.Payed;
            }
            else
            {
                return OrderStatus.Invalid;
            }
        }

        /// <summary>
        /// 当变更卡级时，获取上一条失效订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<Order> GetInvalidOrder(long mallID, long userID)
        {
            OrderProcessStatus opStatus = OrderProcessStatus.Processed | OrderProcessStatus.Succes;
            //var filter = Filter.And();
            var filter = Filter.And(
                Filter.Eq(nameof(Order.MallID), mallID),
                Filter.Eq(nameof(Order.UserID), userID),
                Filter.Eq(nameof(Order.OrderProcessStatus), opStatus),
                Filter.Eq(nameof(Order.Status), 1),
                Filter.Eq(nameof(Order.Del), false),
                Filter.Eq(nameof(Order.OrderStatus), OrderStatus.Invalid));

            return await base.GetAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }
        #endregion
    }
}
