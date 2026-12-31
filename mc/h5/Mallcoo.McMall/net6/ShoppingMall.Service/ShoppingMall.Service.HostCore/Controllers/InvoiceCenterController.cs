using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 发票中心
    /// </summary>
    [Route("invoiceCenter")]
    public class InvoiceCenterController : BaseApiController
    {

        /// <summary>
        /// 开票中心 开票状态通知
        /// </summary>
        /// <returns></returns>
        [HttpPost("status/change/notify")]
        public ResponseModel InvoiceStatusChangeNotify(InvoiceStatusChangeRequest request)
        {
            return InvoiceCenterService.GetInstance.StatusChangeNotify(request);
        }
    }
}
