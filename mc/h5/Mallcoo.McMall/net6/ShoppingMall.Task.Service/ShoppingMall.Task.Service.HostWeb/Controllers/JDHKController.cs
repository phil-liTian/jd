using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.JDHK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东国际（海库）相关任务controller
    /// </summary>
    [Route("JDHK")]
    public class JDHKController :ControllerBase
    {
        /// <summary>
        /// 创建发货单任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("CreateDeliveryOrder")]
        public async Task<JobResponse<string>> CreateDeliveryOrder()
        {
            return await JDHKDeliveryOrderService.GetInstance.CreateDeliveryOrder();
        }


        /// <summary>
        /// 支付单清关任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("CustomDeclare")]
        public JobResponse<string> CustomDeclare()
        {
            return JDHKDeliveryOrderService.GetInstance.CustomDeclare();
        }

        /// <summary>
        /// 支付单清关结果接收任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("DeclareNotify")]
        public JobResponse<string> DeclareNotify()
        {
            return JDHKDeliveryOrderService.GetInstance.DeclareNotify();
        }


        /// <summary>
        /// 资金出境任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("FundOversea")]
        public JobResponse<string> FundOversea()
        {
            return JDHKDeliveryOrderService.GetInstance.FundOversea();
        }

        /// <summary>
        /// 京东pop商品导入任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("POP/Import")]
        public async Task<JobResponse<string>> JDPOPImport() {
            return await JDHKDeliveryOrderService.GetInstance.JDPOPImportJob();
        }


       /// <summary>
       /// 海库京东pop商品消息通知任务
       /// </summary>
       /// <returns></returns>
        [HttpPost("POP/Notify/Job")]
        public async Task<JobResponse<string>> JDPOPNotifyTask() {
            return await JDHKDeliveryOrderService.GetInstance.JDPOPNotifyTask();
        }
    }
}