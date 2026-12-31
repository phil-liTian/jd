using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.Custom
{

    /// <summary>
    /// 分销相关
    /// </summary>
    [RoutePrefix("YOD")]
    public class YODTaskController : BaseController
    {
        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpOrderCreate")]
        public JobResponse DrpOrderCreate()
        {
            try
            {
                return DrpOrderCreateTaskService.GetInstance.DrpOrderCreateJob();
            }
            catch (Exception ex)
            {
                return new JobResponse
                {
                    Code = -1,
                    Message = ex.ToString()
                };
            }

        }

        /// <summary>
        /// 分销钱包数据生成任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpVaultCreate")]
        public JobResponse DrpVaultCreate()
        {
            try
            {
                return DrpVaultCreateTaskService.GetInstance.DrpVaultCreateJob();
            }
            catch (Exception ex)
            {
                return new JobResponse
                {
                    Code = -1,
                    Message = ex.ToString()
                };
            }
        }

        /// <summary>
        /// 分销分账任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpSubAccount")]
        public async Task<JobResponse> DrpSubAccount()
        {
            return await DrpSubAccountTaskService.GetInstance.DrpSubAccountJob();
        }

        /// <summary>
        /// 分销解冻
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpThaw")]
        public JobResponse DrpThaw()
        {
            return DrpThawTaskService.GetInstance.DrpThawJob();
        }

        /// <summary>
        /// 分销退还库存任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpStockReturn")]
        public async Task<JobResponse> DrpStockReturn()
        {
            return await DrpStockReturnService.GetInstance.DrpStockReturnJob();
        }

        /// <summary>
        /// 分销订单任务变更任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpOrderStatus")]
        public JobResponse DrpOrderStatus()
        {
            return DrpOrderStatusTaskService.GetInstance.DrpOrderStatusJob();
        }


        /// <summary>
        /// 用户绑定分销员关系任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpBindTask")]
        public async Task<JobResponse> DrpBindTask()
        {
            return await DrpCustomerBindTaskService.GetInstance.BindJob();
        }

        /// <summary>
        /// 分销-退款通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/OrderReturnNotify")]
        public async Task<JobResponse> OrderReturnNotify()
        {
            return await DrpOrderService.GetInstance.OrderReturnNotifyJob();
        }

        /// <summary>
        /// 分销-积分返点任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/OrderRebateJob")]
        public async Task<JobResponse> OrderRebateJob()
        {
            return await DrpOrderService.GetInstance.OrderRebateJob();
        }

        /// <summary>
        /// 分销-经销商优惠积分返点任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/OrderPromotionRebateJob")]
        public async Task<JobResponse> OrderPromotionRebateJob()
        {
            return await DrpOrderService.GetInstance.OrderPromotionRebateJob();
        }

        /// <summary>
        /// 分销-经销商订单补货通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/DrpAgentOrder/Notify")]
        public async Task<JobResponse> DrpAgentOrderJob()
        {
            return await DrpOrderService.GetInstance.DrpAgentOrderJob();
        }

        /// <summary>
        /// 分销-平台垫货返酒币
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/PlatDunnage/ReturnBonus")]
        public async Task<JobResponse> DrpPlatDunnageReturnBonusJob()
        {
            return await DrpOrderService.GetInstance.DrpPlatDunnageReturnBonusJob();
        }

        /// <summary>
        /// 分销-平台垫货返酒币
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/PickUp/Notify")]
        public async Task<JobResponse> DrpPickUpNotify()
        {
            return await DrpPickUpNotifyTaskService.GetInstance.DrpPickUpNotify();
        }

        /// <summary>
        /// 员工代下单 回滚任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/StaffOrder/Rollback")]
        public async Task<JobResponse<string>> StaffOrderRollback() {
            return await DrpStaffOrderRollbackService.GetInstance.Job();
        }

        /// <summary>
        /// 获取订单的渠道
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Task/Order/Channel")]
        public async Task<JobResponse<string>> GetOrderChannel() {
            return await DrpOrderService.GetInstance.GetOrderChannelJob();
        }
    }
}
