using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Winxin.Controllers
{
    public class WinxinNotifyController : BaseApiController
    {
        /// <summary>
        /// 微信会员卡激活事件通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserOpenCardNotify(WxUserCardOpenCardNotifyRequest request)
        {
            return await WxMemberCardService.WxMemberOpenCardNotify(request);
        }

        /// <summary>
        /// 微信会员卡管理通知（暂时为删卡通知）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserCardManageNotify(WxUserCardManageNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.WeiXin);
            if (request.EventType == "USER_DELETE_MEMBERCARD")
            {
                await observer.DeleteUserCard(new DeleteUserCardRequest() { CardID = request.CardID, AliCardID = request.Code, AlipayUID = request.OpenID, UnionID = request.UnionID });
            }
            return res;
        }
    }
}
