using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东vop相关任务controller
    /// </summary>
    [Route("JDVOP")]
    public class JDVOPController : ControllerBase
    {
        #region token
        /// <summary>
        /// 根据code获取token，非hangfire，手动调用
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetToken")]
        [HttpGet("GetToken")]
        public JobResponse<string> GetToken(string code)
        {
            return JDVOPTokenService.GetInstance.GetToken(code);
        }

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <returns></returns>
        [HttpPost("RefreshToken")]
        [HttpGet("RefreshToken")]
        public JobResponse<string> RefreshToken()
        {
            return JDVOPTokenService.GetInstance.RefreshToken();
        }
        #endregion

        #region 商品
        /// <summary>
        /// 商品导入
        /// </summary>
        /// <returns></returns>
        [HttpPost("ImportProduct")]
        [HttpGet("ImportProduct")]
        public JobResponse<string> ImportProduct()
        {
            return JDVOPProductImportService.GetInstance.ImportProduct();
        }
        #endregion

        #region 消息
        ///// <summary>
        ///// 查询消息
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("QueryMsgList")]
        //[HttpGet("QueryMsgList")]
        //public JobResponse<string> QueryMsgList()
        //{
        //    return JDVOPMsgService.GetInstance.QueryMsgList();
        //}

        ///// <summary>
        ///// 商品模块分组的消息处理
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("HandleProductMsg")]
        //[HttpGet("HandleProductMsg")]
        //public JobResponse<string> HandleProductMsg()
        //{
        //    return JDVOPMsgService.GetInstance.HandleProductMsg();
        //}

        ///// <summary>
        ///// 订单模块分组的消息处理
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("HandleOrderMsg")]
        //[HttpGet("HandleOrderMsg")]
        //public JobResponse<string> HandleOrderMsg()
        //{
        //    return JDVOPMsgService.GetInstance.HandleOrderMsg();
        //}
        #endregion
    }
}