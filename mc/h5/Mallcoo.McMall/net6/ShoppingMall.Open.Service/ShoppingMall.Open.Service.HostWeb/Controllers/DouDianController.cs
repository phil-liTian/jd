using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Open.Business.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖店通知Controller
    /// </summary>
    [Route("DouDian")]
    public class DouDianController : ControllerBase
    {
        /// <summary>
        /// 接收统一消息通知
        /// </summary>
        [HttpPost("ReceiveMsg")]
        [HttpGet("ReceiveMsg")]
        public MsgResponse ReceiveMsg(List<ReceiveMsgModel> receiveMsgModelList)
        {
            return DouDianMsgBusiness.GetInstance.ReceiveMsgByLog(receiveMsgModelList);
        }
    }
}