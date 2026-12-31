using ShoppingMall.Open.Business.DouDian;
using ShoppingMall.Open.Business.Model.Customs;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 抖店通知Controller
    /// </summary>
    [RoutePrefix("DouDian")]
    public class DouDianController : ApiController
    {
        /// <summary>
        /// 接收统一消息通知
        /// </summary>
        [Route("ReceiveMsg")]
        public MsgResponse ReceiveMsg(List<ReceiveMsgModel> receiveMsgModelList)
        {
            return DouDianMsgBusiness.GetInstance.ReceiveMsgByLog(receiveMsgModelList);
        }
    }
}