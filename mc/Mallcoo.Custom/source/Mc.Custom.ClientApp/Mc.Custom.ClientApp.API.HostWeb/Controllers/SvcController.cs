using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.SVC;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class SvcController : BaseApiController
    {

        static SvcService svcService => new SvcService();

        /// <summary>
        /// 创建支付订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CreatePayOrderResponse> CreatePayOrder(CreatePayOrderRequest request)
        {
            var res = await svcService.CreatePayOrder(request, UID);
            return res;
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PaySvcOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await svcService.PaySvcOrderNotify(notify.OrderNo, (double)notify.Amount, notify.TransactionId, notify.PaymentTime,
                (Mc.Mall.Enum.PayType)notify.PayChannel);
            return result;
        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<OrderListResponse> GetOrderList(OrderListRequest request)
        {
            return await svcService.GetOrderList(request, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<OrderDetailResponse> GetOrderDetail(OrderDetailRequest request)
        {
            return await svcService.GetOrderDetail(request, UID);
        }


        /// <summary>
        /// 查询余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QuerySvcBalance(CommonRequest request)
        {
            request.UID = UID;
            var res = await svcService.QuerySvcBalance(request);
            return res;
        }

        /// <summary>
        /// 月光宝盒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryDoorQrCode(CommonRequest request)
        {
            request.UID = UID;
            var res = await svcService.QueryDoorQrCode(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QuerySvcLedgers(GetLedgersRequest request)
        {
            request.UID = UID;
            var res = await svcService.QuerySvcLedgers(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QuerySvcPaymentCode(CommonRequest request)
        {
            request.UID = UID;
            var res = await svcService.QuerySvcPaymentCode(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetGoodsByDay(GetGoodsRequest request)
        {
            request.UID = UID;
            var res = await svcService.GetGoodsByDay(request);
            return res;
        }
    }
}
