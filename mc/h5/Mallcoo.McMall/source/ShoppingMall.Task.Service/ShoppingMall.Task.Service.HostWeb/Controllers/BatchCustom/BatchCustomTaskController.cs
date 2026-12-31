using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.BatchCustom
{

    [RoutePrefix("BacthCustom")]
    public class BatchCustomTaskController : BaseController
    {

        /// <summary>
        /// 更新批量导入明细寄语合成图
        /// </summary>
        /// <returns></returns>
        [Route("Update/WishImg")]
        [HttpPost]
        public async Task<JobResponse> UpdateWishImg()
        {

            return await BCImportDetailService.GetInstance.UpdateWishImg();
        }

        /// <summary>
        /// 订单取消任务
        /// </summary>
        /// <returns></returns>
        [Route("Order/Cancel")]
        [HttpPost]
        public async Task<JobResponse> CancelOrder()
        {
            return await BCOrderService.GetInstance.CancelBatchOrderTask();
        }

        /// <summary>
        /// 批量下单定制单生成任务
        /// </summary>
        /// <returns></returns>
        [Route("Order/Create")]
        [HttpPost]
        public JobResponse CreateCustomOrderTask()
        {
            return CreateCustomOrderTaskService.GetInstance.Job();
        }

        /// <summary>
        /// 批量下单自动退款任务
        /// </summary>
        /// <returns></returns>
        [Route("Order/Auto/Refund")]
        [HttpPost]
        public JobResponse AutoRefundTask()
        {
            return BCReturnOrderService.GetInstance.Job();
        }

        /// <summary>
        /// 批量下单-消费积分
        /// </summary>
        /// <returns></returns>
        [Route("Order/Consum")]
        [HttpPost]
        public JobResponse<string> ConsumeTask()
        {
            try
            {
                return BCConsumeTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(null, ex.ToString());
            }

        }

        /// <summary>
        /// 批量下单-经销商开票信息生成任务
        /// </summary>
        /// <returns></returns>
        [Route("Order/DrpInvoice/Create")]
        [HttpPost]
        public JobResponse<string> DrpInvoiceCreateTask()
        {
            try
            {
                return DrpInvoiceCreateTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(null, ex.ToString());
            }

        }

        /// <summary>
        /// 批量下单-线上开票任务
        /// </summary>
        /// <returns></returns>
        [Route("Order/Invoice")]
        [HttpPost]
        public async Task<JobResponse<string>> BCInvoiceTask()
        {
            try
            {
                return await BCInvoiceTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(null, ex.ToString());
            }

        }

        /// <summary>
        /// 批量下单相关事件
        /// </summary>
        /// <returns></returns>
        [Route("Order/Event")]
        [HttpPost]
        public JobResponse<string> BatchCustomOrderEvent()
        {
            return BatchCustomOrderEventService.GetInstance.Job();
        }
    }
}
