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
        /// 微信会员卡激活事件通知（MALL_AUTH.ACTIVATE_CARD，会员积分服务授权）
        /// </summary>
        [HttpPost]
        public async Task<ResponseModel> UserOpenCardNotify(WxUserCardOpenCardNotifyRequest request)
        {
            return await WxMemberCardService.WxMemberOpenCardNotify(request);
        }

        /// <summary>
        /// 微信小白盒-支付完成页半屏拉新
        /// 接收微信 [会员卡激活事件通知]（MEMBERCARD.ACTIVATE_CARD）
        /// 与现有 UserOpenCardNotify（MALL_AUTH.ACTIVATE_CARD）区分，互不影响
        /// </summary>
        [HttpPost]
        public async Task<ResponseModel> MemberCardActivateNotify(WxUserCardOpenCardNotifyRequest request)
        {
            return await WxMemberCardService.ScanBoxMemberCardActivate(request);
        }

        /// <summary>
        /// 微信会员卡管理通知（暂时为删卡通知）
        /// </summary>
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
