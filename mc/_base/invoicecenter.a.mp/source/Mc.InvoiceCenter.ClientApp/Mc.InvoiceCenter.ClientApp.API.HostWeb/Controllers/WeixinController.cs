using Mc.InvoiceCenter.ClientApp.API.HostCore.Filter;
using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers
{
    public class WeixinController :BaseApiController
    {
        /// <summary>
        /// 微信授权链接获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<string>> GetWxAuthUrl(UserWxAuthRequest request)
        {
            //request.UID = UID;
            try
            {
                return await WeixinService.GetWxAuthUrl(request);
            }
            catch (Exception ex)
            {
                if(!string.IsNullOrEmpty(ex.Message) && ex.Message.Contains("48001"))
                {
                    return new ResponseModel<string> { Code = 0 ,Message = "微信公众账号未授权发票接口"};
                }
                return new ResponseModel<string> { Code = 0, Message = ex.Message };
            }
        }
        /// <summary>
        /// 获取微信Access_Token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WxAccessTokenResponse> GetWxAccessToken(WxAccessTokenRequest request)
        {
            //request.UID = UID;
            return await WeixinService.GetWxAccessToken(request);
        }
        
        /// <summary>
        /// 开票回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OpenInvoiceNotifyResponse> OpenInvoiceNotify(OpenInvoiceNotifyRequest request)
        {
            return await InvoiceService.OpenInvoiceNotify(request);
        }

        /// <summary>
        /// 微信授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> WxAuth(WxAuthRequest request)
        {
            return await InvoiceService.WxAuth(request);
        }

        /// <summary>
        /// 开票回调(票通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PtCommonResponse> InvoiceNotify(PtCommonRequest request)
        {
            return await InvoiceService.PtInvoiceNotify(request);
        }

        /// <summary>
        /// 开票回调(金蝶云)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceJDCNotifyResp> InvoiceJDCNotify(InvoiceJDCNotify request)
        {
            return await InvoiceService.InvoiceJDCNotify(request);
        }

        /// <summary>
        /// 开票回调(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoicePYTNotifyResponse> InvoicePYTNotify(InvoicePYTNotifyRequest request)
        {
            return await InvoiceService.InvoicePYTNotify(request);
        }

        /// <summary>
        /// 开票作废(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoicePYTNotifyResponse> InvoicePYTCancel(InvoicePYTCancelRequest request)
        {
            return await InvoiceService.InvoicePYTCancel(request);
        }

        /// <summary>
        /// 开票问题处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<long>> BWSHOrderDeal(QueryInvoiceStatusRequest request)
        {
            return await InvoiceService.ProOrderDeal(request);
        }
    }
}
