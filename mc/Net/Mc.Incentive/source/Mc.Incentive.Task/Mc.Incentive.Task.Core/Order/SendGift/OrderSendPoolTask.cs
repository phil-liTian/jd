using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.SendGift
{
    /// <summary>
    /// 处理需要发放赠品的订单
    /// </summary>
    public class OrderSendPoolTask
    {
        #region GetInstance
        private static readonly Lazy<OrderSendPoolTask> _lazy = new Lazy<OrderSendPoolTask>(() => { return new OrderSendPoolTask(); });
        public static OrderSendPoolTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 100;

        /// <summary>
        /// 读取一条需要发放赠品的订单，并将其加入赠品发放任务表中
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SendToPool()
        {
            var orderList = await IncentiveOrderService.GetInstance.GetByWaitSend(LIMIT);
            if (orderList == null || orderList.Count == 0) { return; }

            //将订单状态从“待发放”变更为“发放中”
            await IncentiveOrderService.GetInstance.SetWaitSendToSending(orderList.Select(x => x.ID));

            var nowTime = DateTime.Now;

            foreach (var order in orderList)
            {
                Entity.Other.OrderPoolTask poolTaskModel = new Entity.Other.OrderPoolTask()
                {
                    OrderID = order.ID,
                    CreateTime = nowTime,
                    ExecuteCount = 0,
                    IsLock = false,
                    PoolTaskType = Entity.Other.PoolTaskType.SendGift,
                    MallID = order.MallID,
                    State = Enum.StateType.Normal,
                    UpdateTime = nowTime
                };
                await IncentiveOrderService.GetInstance.InsertPayTask(poolTaskModel);
            }
        }
    }
}
