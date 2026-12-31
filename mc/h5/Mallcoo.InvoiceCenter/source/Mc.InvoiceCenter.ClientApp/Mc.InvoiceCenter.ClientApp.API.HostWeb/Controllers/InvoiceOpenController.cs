using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel.O_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb.Controllers
{
    public class InvoiceOpenController : ApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceBackResponse> InvoiceOpenBack(List<InvoiceBackModel> request)
        {
            return await InvoiceOpenService.O_InvoiceOpenBack(request);
        }
    }
}