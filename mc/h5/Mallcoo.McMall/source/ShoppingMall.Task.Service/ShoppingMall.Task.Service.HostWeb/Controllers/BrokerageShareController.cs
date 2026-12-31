using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.BrokerageShare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分账相关Controller
    /// </summary>
    [RoutePrefix("BrokerageShare")]
    public class BrokerageShareController : BaseController
    {
        /// <summary>
        /// 标准分账任务
        /// </summary>
        /// <returns></returns>
        [Route("Share")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> Share()
        {
            return BrokerageShareService.GetInstance.Share();
        }

        /// <summary>
        /// 标准分账解冻任务
        /// </summary>
        /// <returns></returns>
        [Route("Unfreeze")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> UnFreeze()
        {
            return BrokerageShareService.GetInstance.UnFreeze();
        }
    }
}