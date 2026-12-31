using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.MemberPro.ContractModel;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.MemberPro.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderController : BaseApiController
    {
        private readonly OrderSubmitService orderSubmitService;

        public OrderController(OrderSubmitService orderSubmitService)
        {
            this.orderSubmitService = orderSubmitService;
        }

        /// <summary>
        /// 确认订单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<OrderConfirmModel>> Confirm(OrderConfirmRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await orderSubmitService.Confirm(request);
        }

        /// <summary>
        ///  获取价格规格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<object> GetPriceSpecByCardLevel(GetPriceSpecRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await orderSubmitService.GetPriceSpecByCardLevel(request,true);
        }
        
        /// <summary>
        /// 兑换码检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public object CheckRedeemCode(OrderConfirmRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return orderSubmitService.CheckRedeemCode(request);
        }
        /// <summary>
        /// 获取此商场的付费会员协议配置内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Tuple<string, string>>> GetAgreement(GetAgreementRequest request)
        {
            return await orderSubmitService.GetAgreement(request);
        }

        /// <summary>
        /// 提交订单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<OrderSubmitModel>> Submit(OrderSubmitRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await orderSubmitService.Submit(request, WebConfig.CompletePay_Url, WebConfig.Pay_ExpireMintues);
        }

        /// <summary>
        /// 获取支付结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<GetPayResultModel>> GetPayResult(GetPayResultRequest request)
        {
            return await orderSubmitService.GetPayResult(request);
        }
    }
}