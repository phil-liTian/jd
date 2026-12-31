using Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers;
using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel.AliPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb.Controllers
{
    public class AliPayController : BaseApiController
    {
        /// <summary>
        /// 查询指定用户所有的有效抬头列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryInvoiceTitleResponse> QueryInvoiceTitle(QueryInvoiceTitleRequest request)
        {
            return await AliPayService.QueryInvoiceTitle(request);
        }

        /// <summary>
        /// 简单模式发票回传接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceSyncResponse> InvoiceSync(InvoiceSyncRequest request)
        {
            return await AliPayService.InvoiceSync(request);
        }
    }
}