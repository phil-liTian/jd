using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.Service.HostWeb.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    [Route("Invoice")]
    public class InvoiceController : ControllerBase
    {
        /// <summary>
        /// 订单自动开票
        /// </summary>
        /// <returns></returns>
        [HttpPost("OrderInvoicing")]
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
