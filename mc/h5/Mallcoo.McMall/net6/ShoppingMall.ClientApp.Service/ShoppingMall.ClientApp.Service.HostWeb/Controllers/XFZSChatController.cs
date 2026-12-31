using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.XFZS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 消费助手Controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class XFZSChatController : BaseApiController
    {
        /// <summary>
        /// 消费积分场景请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ChatResponse<XFZSChatModel>> DivScenario(DivScenarioRequest request)
        {
            return await XfzsAigcChatService.GetInstance.DivScenario(request, UID);
        }
        
        /// <summary>
        /// 消费积分场景请求接口（采用FunctionCall）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ChatResponse<XFZSChatModel>> DivScenarioWithFunctionCall(DivScenarioRequest request)
        {
            return await XfzsAigcChatServiceWithFunctionCall.GetInstance.DivScenario(request, UID);
        }
    }
}