using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 将待扣积分的订单压入任务池中
    /// </summary>
    public class OrderPayPoolTask
    {
        #region GetInstance
        private static readonly Lazy<OrderPayPoolTask> _lazy = new Lazy<OrderPayPoolTask>(() => { return new OrderPayPoolTask(); });
        public static OrderPayPoolTask GetInstance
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
        /// 读取一条需要扣除积分的订单，并将其加入扣除积分任务表中
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task PayToPool()
        {
            var orderList = await IncentiveOrderService.GetInstance.GetByWaitPay(LIMIT);
            if (orderList == null || orderList.Count == 0) { return; }

            //批量将已取到的待扣除订单从“待处理”变更为“处理中”
            await IncentiveOrderService.GetInstance.SetWaitPayPayToProcessing(orderList.Select(x => x.ID));

            var nowTime = DateTime.Now;
            foreach (var order in orderList)
            {
                Entity.Other.OrderPoolTask poolTaskModel = new Entity.Other.OrderPoolTask()
                {
                    OrderID = order.ID,
                    CreateTime = nowTime,
                    ExecuteCount = 0,
                    IsLock = false,
                    PoolTaskType = Entity.Other.PoolTaskType.Pay,
                    MallID = order.MallID,
                    State = Enum.StateType.Normal,
                    UpdateTime = nowTime
                };
                await IncentiveOrderService.GetInstance.InsertPayTask(poolTaskModel);
            }
        }
    }
}
