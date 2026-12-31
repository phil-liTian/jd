using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDSend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东相关
    /// </summary>
    public class JDController : ApiController
    {
        /// <summary>
        /// 刷新获取JD售后单ID任务
        /// </summary>
        /// <returns></returns>
        public JobResponse GetSaleServiceIDTask()
        {
            var result = new JobResponse();
            JDGetServiceIDTaskService.GetInstance.JDGetServiceIDTask();
            //todo

            return result;
        }

        /// <summary>
        /// 自动创建京东速配订单
        /// </summary>
        /// <returns></returns>
        public JobResponse JDSendCreate() {
            var result = new JobResponse();
            JDSendCreateService.GetInstance.AutoCreateJDSendOrder();
            //todo

            return result;
        }
    }
}
