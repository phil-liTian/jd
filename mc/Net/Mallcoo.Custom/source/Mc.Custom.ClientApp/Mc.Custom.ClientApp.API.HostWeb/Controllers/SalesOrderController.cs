using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 电商销售订单发布-订阅事件
    /// </summary>
    public class SalesOrderController : BaseApiController
    {
        #region MQ消息订阅

        /// <summary>
        /// 消息订阅 - 电商订单支付成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> SalesOrderPaySuccessNotify(SalesDataSyncRequest request)
        {
            return await SalesOrderService.SalesOrderfPaySuccessNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 电商订单退款成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> SalesOrderRefundSuccessNotify(SalesDataReturnSyncRequest request)
        {
            return await SalesOrderService.SalesOrderfRefundSuccessNotify(request);
        }

        /// <summary>
        /// 消费订阅--电商收货地址变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> ECommerceAddressChange(ECommerceAddressChangeRequest request)
        {
            return await SalesOrderService.ECommerceAddressChange(request);
        }

        #endregion
    }
}
