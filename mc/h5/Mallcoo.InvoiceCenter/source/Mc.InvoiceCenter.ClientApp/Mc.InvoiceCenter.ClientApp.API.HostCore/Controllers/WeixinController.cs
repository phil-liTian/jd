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
            return await WeixinService.GetWxAuthUrl(request);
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
    }
}
