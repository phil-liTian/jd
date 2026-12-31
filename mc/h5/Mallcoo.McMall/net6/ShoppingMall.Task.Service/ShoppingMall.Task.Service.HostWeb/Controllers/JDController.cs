using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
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
    [Route("JD")]
    public class JDController : BaseController
    {
        /// <summary>
        /// 刷新获取JD售后单ID任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetSaleServiceIDTask")]
        public JobResponse<string> GetSaleServiceIDTask()
        {
            var result = new JobResponse(); try
            {

                JDGetServiceIDTaskService.GetInstance.JDGetServiceIDTask();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 自动创建京东速配订单
        /// </summary>
        /// <returns></returns>
        [HttpPost("JDSendCreate")]
        public JobResponse<string> JDSendCreate()
        {
            try
            {
                JDSendCreateService.GetInstance.AutoCreateJDSendOrder();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }
    }
}
