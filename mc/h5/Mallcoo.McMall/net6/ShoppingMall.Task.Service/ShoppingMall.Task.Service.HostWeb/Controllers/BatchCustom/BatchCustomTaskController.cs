using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.BatchCustom;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.BatchCustom
{

    [Route("BacthCustom")]
    public class BatchCustomTaskController : BaseController
    {

        /// <summary>
        /// 更新批量导入明细寄语合成图
        /// </summary>
        /// <returns></returns>
        [HttpPost("Update/WishImg")]
        public async Task<JobResponse> UpdateWishImg()
        {

            return await BCImportDetailService.GetInstance.UpdateWishImg();
        }

        /// <summary>
        /// 订单取消任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Order/Cancel")]
        public async Task<JobResponse> CancelOrder()
        {
            return await BCOrderService.GetInstance.CancelBatchOrderTask();
        }

        /// <summary>
        /// 批量下单定制单生成任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Order/Create")]
        public JobResponse CreateCustomOrderTask()
        {
            return CreateCustomOrderTaskService.GetInstance.Job();
        }

        /// <summary>
        /// 批量下单自动退款任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("Order/Auto/Refund")]
        public JobResponse AutoRefundTask()
        {
            return BCReturnOrderService.GetInstance.Job();
        }

        /// <summary>
        /// 批量下单-消费积分
        /// </summary>
        /// <returns></returns>
        [HttpPost("Order/Consum")]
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
        [HttpPost("Order/DrpInvoice/Create")]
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
        [HttpPost("Order/Invoice")]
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
        [HttpPost("Order/Event")]
        public JobResponse<string> BatchCustomOrderEvent()
        {
            return BatchCustomOrderEventService.GetInstance.Job();
        }
    }
}
