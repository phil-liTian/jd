using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.JDVOP;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东vop相关任务
    /// </summary>
    [Route("JDVOP")]
    public class JDVOPController : BaseController
    {
        /// <summary>
        /// 查询消息
        /// </summary>
        /// <returns></returns>
        [HttpPost("QueryMsgList")]
        [HttpGet("QueryMsgList")]
        public JobResponse<string> QueryMsgList()
        {
            return JDVOPMsgService.GetInstance.QueryMsgList();
        }

        /// <summary>
        /// 商品模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        [HttpPost("HandleProductMsg")]
        [HttpGet("HandleProductMsg")]
        public JobResponse<string> HandleProductMsg()
        {
            return JDVOPMsgService.GetInstance.HandleProductMsg();
        }


        /// <summary>
        /// 订单模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        [HttpPost("HandleOrderMsg")]
        [HttpGet("HandleOrderMsg")]
        public JobResponse<string> HandleOrderMsg()
        {
            return JDVOPMsgService.GetInstance.HandleOrderMsg();
        }
    }
}
