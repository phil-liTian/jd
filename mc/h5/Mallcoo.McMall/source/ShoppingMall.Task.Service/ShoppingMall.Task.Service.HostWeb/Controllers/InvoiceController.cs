using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    [RoutePrefix("Invoice")]
    public class InvoiceController : ApiController
    {
        /// <summary>
        /// 订单自动开票
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("OrderInvoicing")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse> Order()
        {
            var result = new JobResponse();
            try
            {
                await InvoiceTaskService.GetInstance.Excute();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
