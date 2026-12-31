using Dop.Api.OrderLogisticsAdd.Param;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian
{
    /// <summary>
    /// 订单发货 service
    /// </summary>
    public class OrderDeliverService
    {
        #region GetInstance
        private static Lazy<OrderDeliverService> lazy => new Lazy<OrderDeliverService>(() => { return new OrderDeliverService(); });
        public static OrderDeliverService GetInstance => lazy.Value;
        private OrderDeliverService() { }
        #endregion

        #region Init

        /// <summary>
        /// 抖店订单发货任务表 仓储
        /// </summary>
        private DouDianOrderDeliverTaskRepository douDianOrderDeliverTaskRep => RepositoryContainer.Resolve<DouDianOrderDeliverTaskRepository>();

        /// <summary>
        /// 抖店订单 仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();
        #endregion

        /// <summary>
        /// 待处理任务获取数量
        /// </summary>
        private const int TASK_WAIT_LIMIT = 10;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int TASK_MAX_COUNT = 3;


        /// <summary>
        /// 订单发货
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> OrderDeliver()
        {
            #region 获取一批待处理任务
            List<DouDianOrderDeliverTask> taskList = douDianOrderDeliverTaskRep.GetBatchWait(TASK_WAIT_LIMIT, TASK_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            //单条任务处理
            foreach (DouDianOrderDeliverTask task in taskList)
            {
                await HandleTask(task);
            }

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task HandleTask(DouDianOrderDeliverTask task)
        {
            #region 获取对应订单
            //获取猫酷订单
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.GetByID(task.OrderID);
            }
            if (order == null)
            {
                douDianOrderDeliverTaskRep.Finish(task.ID, false, $"未获取到对应订单信息，orderID：{task.OrderID}");
                return;
            }
            //获取抖店订单
            DouDianOrder doudianOrder = douDianOrderRep.GetBaseByMcOrderID(order.ID);
            if (doudianOrder == null)
            {
                douDianOrderDeliverTaskRep.Finish(task.ID, false, $"未获取到对应抖店订单信息，orderID：{task.OrderID}");
                return;
            }
            #endregion

            //抖店订单发货
            OrderLogisticsAddParam deliverRequest = new OrderLogisticsAddParam()
            {
                OrderId = doudianOrder.OrderID,
                Company = order.ExpressComName,
                CompanyCode = order.ExpressComCode,
                LogisticsCode = order.ExpressNumber
            };
            //注：抖店需要传其能够识别的公司code，从猫酷电商已有开普勒订单中能看到物流公司都是“京东自营”，code则千奇百怪，比如：JD、jdcpt、1327、463、2087
            if (order.ProductSource3TP == Enum.ProductSource3TP.JDCPT)
            {
                deliverRequest.CompanyCode = DouDianUtil.GetCompanyCode(order.ExpressComCode);
            }
            var deliverResponse = await DouDianHttpService.GetInstance.OrderLogisticsAdd(order.MallID, deliverRequest);
            if (!deliverResponse.IsSuccess)
            {
                douDianOrderDeliverTaskRep.Finish(task.ID, false, $"抖店发货失败，orderID：{task.OrderID}，msg：{deliverResponse.msg}");
                return;
            }

            douDianOrderDeliverTaskRep.Finish(task.ID, true, "发货成功");
        }
    }
}
