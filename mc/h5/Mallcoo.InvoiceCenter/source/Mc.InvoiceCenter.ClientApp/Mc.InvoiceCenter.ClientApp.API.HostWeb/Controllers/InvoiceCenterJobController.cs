using Mc.InvoiceCenter.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class InvoiceCenterJobController : ApiController
    {
        private InvoiceCenterJobService jobService => new InvoiceCenterJobService();

        /// <summary>
        /// 订单过期
        /// </summary>
        /// <returns></returns>
        public Raven.Rpc.IContractModel.ResponseModel<int> InvoiceOrderExpired()
        {
            new Task(async () => await jobService.InvoiceOrderExpired()).Start();
            return new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
        }

      
    }
}
