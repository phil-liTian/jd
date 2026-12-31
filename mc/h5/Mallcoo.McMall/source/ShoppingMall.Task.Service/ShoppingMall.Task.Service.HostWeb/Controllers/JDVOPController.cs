using Mc.HF.ContractModels;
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
    [RoutePrefix("JDVOP")]
    public class JDVOPController : ApiController
    {
        #region token
        /// <summary>
        /// 根据code获取token，非hangfire，手动调用
        /// </summary>
        /// <returns></returns>
        [Route("GetToken")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> GetToken(string code)
        {
            return JDVOPTokenService.GetInstance.GetToken(code);
        }

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <returns></returns>
        [Route("RefreshToken")]
        [HttpPost]
        [HttpGet]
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
        [Route("ImportProduct")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> ImportProduct()
        {
            return JDVOPProductImportService.GetInstance.ImportProduct();
        }
        #endregion

        #region 消息
        /// <summary>
        /// 查询消息
        /// </summary>
        /// <returns></returns>
        [Route("QueryMsgList")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> QueryMsgList()
        {
            return JDVOPMsgService.GetInstance.QueryMsgList();
        }

        /// <summary>
        /// 商品模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        [Route("HandleProductMsg")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> HandleProductMsg()
        {
            return JDVOPMsgService.GetInstance.HandleProductMsg();
        }

        /// <summary>
        /// 订单模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        [Route("HandleOrderMsg")]
        [HttpPost]
        [HttpGet]
        public JobResponse<string> HandleOrderMsg()
        {
            return JDVOPMsgService.GetInstance.HandleOrderMsg();
        }
        #endregion
    }
}