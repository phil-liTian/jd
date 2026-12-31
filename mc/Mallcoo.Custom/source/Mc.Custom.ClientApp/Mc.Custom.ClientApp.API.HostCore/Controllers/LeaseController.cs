using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using Mc.PayCenter.Protocol;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 物品租借
    /// </summary>
    public class LeaseController : BaseApiController
    {
        /// <summary>
        /// 获取租借配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LeaseConfigResponse> LeaseConfig(LeaseConfigRequest request)
        {
            return await LeaseService.GetLeaseConfig(request);
        }

        /// <summary>
        /// 租借物品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemsResponse> LeaseItems(LeaseItemsRequest request)
        {
            return await LeaseService.GetLeaseItems(request,UID);
        }

        /// <summary>
        /// 预约租借
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BookLeaseModel>> BookLease(BookLeaseRequest request)
        {
            return await LeaseService.BookLease(request,UID);
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayBookOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.PayBookOrderNotify(notify);
        }

        /// <summary>
        /// 获取租借列表页的配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseItemsConfigResponse> LeaseItemsConfig(LeaseItemsConfigRequest request)
        {
            return await LeaseService.GetLeaseItemsConfig(request, UID);
        }
        /// <summary>
        /// 订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LeaseOrdersResponse> LeaseOrders(LeaseOrdersRequest request)
        {
            return await LeaseService.GetLeaseOrders(request, UID);
        }
        /// <summary>
        /// 订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseResultModel>> LeaseResult(LeaseResultRequest request)
        {
            return await LeaseService.GetLeaseResult(request, UID);
        }
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<LeaseOrdersModel>> cancelOrder(cancelOrderRequest request)
        {
            return await LeaseService.cancelOrder(request, UID);
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await LeaseService.RefundCallBackNotify(notify);
        }
    }
}
