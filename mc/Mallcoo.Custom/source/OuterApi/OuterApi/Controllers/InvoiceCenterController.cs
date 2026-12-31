using Mc.Custom.ClientApp.Service.ContractModel.OuterAPI;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Newtonsoft.Json;
using OuterApi.Models;
using OuterApi.Models.JinMao;
using OuterApi.Models.WeBank;
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 发票中心
    /// </summary>
    public class InvoiceCenterController : BaseApiController
    {
        /// <summary>
        /// 开票回调(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoicePYTNotifyResponse> PYTNotify([FromBody] InvoicePYTNotifyRequest request)
        {
            return await Mc.InvoiceCenter.Client.APIClient.GetInstance.InvoicePYTNotifyAsync(request);
        }

        /// <summary>
        /// 开票作废(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoicePYTNotifyResponse> PYTCancel([FromBody] InvoicePYTCancelRequest request)
        {
            return await Mc.InvoiceCenter.Client.APIClient.GetInstance.InvoicePYTCancelAsync(request);
        }
    }
}