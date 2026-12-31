using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Open.Business.JDSendFullTrace;
using ShoppingMall.Open.Business.Model.JDSendFullTrace;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    public class JDSendFullTraceController : BaseController
    {
        /// <summary>
        /// 全程跟踪回调接口
        /// </summary>
        [HttpPost]
        //[System.Web.Http.ActionName("FullTrace")]
        [Route("api/JDSendFullTrace/FullTrace")]
        public JDSendFullTraceResponse FullTrace(JDSendFullTraceRequest request)
        {
            return JDSendFullTraceBusiness.GetInstance.FullTrace(request);
        }
        
    }
}