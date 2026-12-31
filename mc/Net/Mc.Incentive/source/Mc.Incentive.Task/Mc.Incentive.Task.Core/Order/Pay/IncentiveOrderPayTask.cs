using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Entity.Record;
using Mc.Incentive.Task.Code;
using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    public class IncentiveOrderPayTask
    {
        #region Init
        private static readonly Lazy<IncentiveOrderPayTask> _lazy = new Lazy<IncentiveOrderPayTask>(() => { return new IncentiveOrderPayTask(); });
        public static IncentiveOrderPayTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }

        private IncentiveOrderPayTask() { }
        #endregion

        /// <summary>
        /// 重试执行次数
        /// </summary>
        private const int EXECUTECOUNT = 1;
        /// <summary>
        /// 重试间隔（单位：秒）
        /// </summary>
        private const int INTERVALSECONDS = 60;

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 100;

        /// <summary>
        /// 获取需要扣除积分的订单任务
        /// </summary>
        public async System.Threading.Tasks.Task GetOrderPay()
        {
            var orderTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(PoolTaskType.Pay, EXECUTECOUNT, INTERVALSECONDS, LIMIT);
            if (orderTaskList == null || orderTaskList.Count == 0) { return; }

            //锁定这批准备执行的任务
            await IncentiveOrderService.GetInstance.SetOrderPoolManyLock(orderTaskList.Select(x => x.ID));

            foreach (var orderTask in orderTaskList)
            {
                await ToPay(orderTask);
            }
        }

        /// <summary>
        /// 订单支付（扣除积分）
        /// </summary>
        /// <param name="orderTask">订单任务</param>
        /// <param name="order"></param>
        private async System.Threading.Tasks.Task ToPay(OrderPoolTask orderTask)
        {
            var nowTime = DateTime.Now;
            //获取订单实体
            var order = await IncentiveOrderService.GetInstance.GetOrderByID(orderTask.OrderID);

            //扣除积分
            ClientUser.Service.ContractModel.BonusPostResponse response = await ModifyVipBonus(order,orderTask);
            
            Enum.OrderOperationType ooType = Enum.OrderOperationType.PlaceAnOrder;
            
            orderTask.ExecuteCount += 1;
            orderTask.IsLock = false;
            orderTask.LockTime = nowTime;
            orderTask.UpdateTime = nowTime;
            if (response.Code == (int)TaskCode.Success || response.Code == (int)TaskCode.RepeatSubmit)
            {
                orderTask.State = Enum.StateType.Deleted;
                order.OrderState = Enum.OrderStateType.Success;
                //添加统计信息
                await Statisice(order, nowTime);
            }
            else
            {
                order.OrderState = Enum.OrderStateType.Fail;
                ooType = Enum.OrderOperationType.PlaceAnOrderFail;
                //添加一条库存回滚任务（当积分扣除失败时）
                await AddRollBackTask(order, nowTime);
            }
            //记录订单生命周期
            await AddOrderLifeCycle(order, ooType, nowTime);
            //更新订单池任务状态
            await IncentiveOrderService.GetInstance.UpdateOrderPoolTask(orderTask);
            //如果当前已达该任务池最大执行次数或当前任务已经执行成功，则更新对应订单状态
            if (orderTask.ExecuteCount >= EXECUTECOUNT || orderTask.State == Enum.StateType.Deleted)
            {
                await IncentiveOrderService.GetInstance.UpdateOrderByPay(order);
            }
        }

        #region 扣除积分
        /// <summary>
        /// 扣除积分
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="orderTask">订单任务实体</param>
        /// <returns></returns>
        private async Task<ClientUser.Service.ContractModel.BonusPostResponse> ModifyVipBonus(IncentiveOrder order,OrderPoolTask orderTask)
        {
            var bonus = -(order.SubtractScore * order.SendIARCount);
            var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Bonus = bonus,
                BonusAction = ClientUser.Enum.BonusAction.FullGift_Redu,
                BonusTime = order.CreateTime,
                MallID = order.MallID,
                RefID = order.OrderNumber,
                UserID = order.UserID
            };
            ClientUser.Service.ContractModel.BonusPostResponse response = null;
            try
            {
                response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
            }
            catch (Exception ex)
            {
                response = new ClientUser.Service.ContractModel.BonusPostResponse() { Code = -1, Message = ex.ToString() };
            }

            orderTask.Request = Newtonsoft.Json.JsonConvert.SerializeObject(bonusRequest);
            orderTask.Response = string.IsNullOrEmpty(response.Message) ? "流程完成" : response.Message;

            return response;
        }
        #endregion

        #region 记录订单生命周期
        /// <summary>
        /// 记录订单生命周期
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="ooType">操作类别</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddOrderLifeCycle(IncentiveOrder order, Enum.OrderOperationType ooType, DateTime nowTime)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = ooType,
                OperatingMsg = "自动扣除积分",
                OperatingTime = nowTime
            };
            await IncentiveOrderService.GetInstance.AddOrderLife(orderLifeModel);
        }
        #endregion

        #region 添加一条库存回滚任务
        /// <summary>
        /// 添加一条库存回滚任务
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddRollBackTask(IncentiveOrder order, DateTime nowTime)
        {
            InventoryRollbackTask irTaskModel = new InventoryRollbackTask()
            {
                CreateTime = nowTime,
                ExcuteCount = 0,
                IARID = order.IARID,
                IBRID = order.IBRID,
                //MallID = order.MallID,
                State = Enum.StateType.Normal,
                StoreCount = order.SendIARCount,
                UpdateTime = nowTime
            };
            await InventoryRollbackTaskService.GetInstance.InsertTask(irTaskModel);
        }
        #endregion

        #region 统计
        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="order"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task Statisice(IncentiveOrder order, DateTime nowTime)
        {
            #region 当前满赠的每日统计
            DailyStatisice dailySModel = new DailyStatisice()
            {
                CreateTime = nowTime,
                IARID = order.IARID,
                IBRID = order.IBRID,
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
                CreateDay = Mc.Web.Util.Common.GetDaysNumber()
            };
            await StatisiceService.GetInstance.DailyUpdateOrInsert(dailySModel);
            #endregion
            #region 不分满赠的每日统计
            TotalStatisice totalSModel = new TotalStatisice()
            {
                CreateTime = nowTime,
                CreateDay = Mc.Web.Util.Common.GetDaysNumber(),
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
            };
            await StatisiceService.GetInstance.TotalUpdateOrInsert(totalSModel);
            #endregion
        }
        #endregion
    }
}
