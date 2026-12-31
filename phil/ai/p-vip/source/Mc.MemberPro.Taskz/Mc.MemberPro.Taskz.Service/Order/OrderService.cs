using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 订单 service
    /// </summary>
    public class OrderService
    {
        #region 初始化
        /// <summary>
        /// 订单 - 异步仓储
        /// </summary>
        private readonly OrderRepositoryAsync OrderRepAsync;
        /// <summary>
        /// 订单过期任务 - 异步仓储
        /// </summary>
        private readonly OrderExpireTaskRepositoryAsync OrderExpireTaskRepAsync;

        public OrderService(OrderRepositoryAsync orderRepositoryAsync, OrderExpireTaskRepositoryAsync orderExpireTaskRepositoryAsync)
        {
            this.OrderRepAsync = orderRepositoryAsync;
            this.OrderExpireTaskRepAsync = orderExpireTaskRepositoryAsync;
        }
        #endregion

        /// <summary>
        /// 根据用户最后一条订单
        /// </summary>
        /// <param name="ids">订单ID集合</param>
        /// <returns></returns>
        public async Task<Order> GetLastOrder(long mallID, long userID, Enum.MemberPlusOperateType operateType)
        {
            return await OrderRepAsync.GetLastOrder(mallID, userID, operateType);
        }

        /// <summary>
        /// 当变更卡级时，获取上一条失效订单
        /// </summary>
        /// <param name="ids">订单ID集合</param>
        /// <returns></returns>
        public async Task<Order> GetInvalidOrder(long mallID, long userID)
        {
            return await OrderRepAsync.GetInvalidOrder(mallID, userID);
        }

        /// <summary>
        /// 根据订单ID集合获取对应的订单集合
        /// </summary>
        /// <param name="ids">订单ID集合</param>
        /// <returns></returns>
        public async Task<List<Order>> GetOrderListByIDs(List<long> ids)
        {
            return await OrderRepAsync.GetListByIDs(ids);
        }

        /// <summary>
        /// 获取需要进行过期的订单ID
        /// </summary>
        /// <param name="limit">每次获取的条数</param>
        /// <returns></returns>
        public async Task<List<OrderExpireTask>> GetOrderExpire(int limit)
        {
            return await OrderExpireTaskRepAsync.GetListByExpire(limit);
        }

        /// <summary>
        /// 完成订单过期任务
        /// </summary>
        /// <param name="ids">订单过期任务主键集合</param>
        /// <returns></returns>
        public async Task TaskComplete(List<string> ids)
        {
            await OrderExpireTaskRepAsync.TaskComplete(ids);
        }
    }
}
