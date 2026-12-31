using Mc.HF.ContractModels;
using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Taskz;
using Mc.Incentive.Task.ContractModel.DTO.Order;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Taskz;
using Mc.Incentive.Task.Service.Config;
using Mc.Incentive.Task.Service.mq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 订单推送队列服务
    /// </summary>
    public class OrderPushMqService
    {
        #region Init
        private static Lazy<OrderPushMqService> lazy = new Lazy<OrderPushMqService>(() => { return new OrderPushMqService(); });
        public static OrderPushMqService GetInstance => lazy.Value;
        private OrderPushMqService() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 满赠推送队列任务 异步仓储实例
        /// </summary>
        private IncentivePushMqTaskRepositoryAsync _incentivePushMqTaskRepoAsync => RepositoryContainer.Resolve<IncentivePushMqTaskRepositoryAsync>();

        /// <summary>
        /// 满赠订单仓储实例
        /// </summary>
        private IncentiveOrderRepositoryAsync _orderRepoAsync => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的待处理任务数量
        /// </summary>
        private const int LIMIT = 50;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int MAX_COUNT = 5;

        /// <summary>
        /// 推送消息
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> PushMq()
        {
            #region 获取一批待处理任务
            List<IncentivePushMqTask> taskList = await _incentivePushMqTaskRepoAsync.GetWaitList(LIMIT, MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到需要处理的任务");
            }
            #endregion

            //获取其对应的所有订单
            List<IncentiveOrder> orderList = await _orderRepoAsync.GetSTListByIds(taskList.Select(x => x.OrderID));

            foreach (var task in taskList)
            {
                IncentiveOrder order = orderList.FirstOrDefault(x => x.ID == task.OrderID);

                //处理任务
                await HandleTask(task, order);
            }

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
        }

        private async System.Threading.Tasks.Task HandleTask(IncentivePushMqTask task, IncentiveOrder order)
        {
            if (order == null)
            {
                await TaskFinish(false, task.ID, "未找到对应订单信息");
            }

            //获取要推送的实体
            OrderPushMqRequest request = Mc.Util.ModelConverter.ConvertObject<IncentiveOrder, OrderPushMqRequest>(order);
            request.OrderTime = order.CreateTime;

            //推送消息
            bool pubResult = RabbitMqClient.GetDefaultClient().Publish<OrderPushMqRequest>(request, ServiceConfig.RabbitMq_OrderPush_RouteKey, ServiceConfig.RabbitMq_OrderPush_Exchange);
            await TaskFinish(pubResult, task.ID, "推送到消息队列失败");
        }

        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task TaskFinish(bool isSuccess, string id, string desc)
        {
            if (isSuccess)
            {
                await _incentivePushMqTaskRepoAsync.Success(id);
            }
            else
            {
                await _incentivePushMqTaskRepoAsync.Fail(id, desc);
            }
        }
    }
}
