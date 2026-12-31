using Mc.HF.ContractModels;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ReturnOrder;
using ShoppingMall.ContractModel.ReturnOrder.Request;
using ShoppingMall.ContractModel.ReturnOrder.Response;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Service.HostCore.Filter;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class ReturnOrderController : BaseApiController
    {
        /// <summary>
        /// 一步自动退款，需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("ReturnOrder/AutoRefund")]
        public async Task<ResponseModel<AutoRefundModel>> AutoRefundSigned(AutoRefundRequest request)
        {
            return await ReturnOrderService.GetInstance.AutoRefund(request);
        }

        /// <summary>
        /// 批量一步自动退款，需要签名  
        /// 掉此方法需要考虑超时的风险
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        [ValidateSign]
        [Route("ReturnOrder/AutoRefundBatch")]
        public async Task<ResponseModel<AutoRefundBatchResponse>> AutoRefundBatch(AutoRefundBatchRequest request)
        {
            return await ReturnOrderService.GetInstance.AutoRefundBatch(request);
        }

        /// <summary>
        /// 自动退款任务 - 由Hangfire调度
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnOrder/AutoRefundTask")]
        public async Task<JobResponse> AutoRefundTask(JobRequest<string> request)
        {
            var res = new JobResponse();
            if (request == null || string.IsNullOrEmpty(request.Data))
            {
                res.Code = -1;
                res.Message = "Data is null";
                return res;
            }
            var refundRes = await ReturnOrderService.GetInstance.AutoRefundTask(request.Data);

            res.Code = refundRes.Code == (int)CodeEnum.Success ? 1 : -1;
            res.Message = refundRes.Message;
            return res;
        }

        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("ReturnOrder/AutoRefundPay")]
        public ResponseModel AutoRefundPaySigned(AutoRefundPayRequest request)
        {
            return ReturnOrderService.GetInstance.AutoRefundPay(request);
        }


        /// <summary>
        /// 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("ReturnOrder/AddRefundOrder")]
        public async Task<ResponseModel<AutoRefundModel>> AddRefundOrderSigned(AutoRefundRequest request)
        {
            return await ReturnOrderService.GetInstance.AddRefundOrder(request);
        }

        /// <summary>
        /// 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateSign]
        [Route("ReturnOrder/RefundOrderReject")]
        public ResponseModel RefundOrderRejectSigned(RefundOrderRejectRequest request)
        {
            return ReturnOrderService.GetInstance.RefundOrderReject(request);
        }

        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnOrder/AutoRejectTask")]
        public JobResponse AutoRejectTask(JobRequest<string> request)
        {
            var res = new JobResponse();
            if (request == null || string.IsNullOrEmpty(request.Data))
            {
                res.Code = -1;
                res.Message = "Data is null";
                return res;
            }
            var refundRes = ReturnOrderService.GetInstance.AutoRejectTask(request.Data);

            res.Code = refundRes.Code == (int)CodeEnum.Success ? 1 : -1;
            res.Message = refundRes.Message;
            return res;
        }

        /// <summary>
        /// 批量查询退款单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnOrder/GetReturnOrderBatch")]
        public ResponseModel<ReturnOrderSearchResponse> GetReturnOrderBatch(GetReturnOrderBatchRequest request)
        {
            return ReturnOrderService.GetInstance.GetReturnOrderBatch(request);
        }


        /// <summary>
        /// 自动审核自动确认退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnOrder/AutoApproveAndDelivered")]
        public async Task<ResponseModel> AutoApproveAndDelivered(AutoApproveAndDeliveredRequest request)
        {
            return await ReturnOrderService.GetInstance.AutoApproveAndDelivered(request);
        }

    }
}
