using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Alipay.Controllers
{
    public class AlipayNotifyController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel> UserCardNotify(ApliUserCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.AliPay);
            if (request.Event_Code == "CARD_STATUS_CHANGE" && request.Card_Status == "UNBUND")
            {
                await observer.DeleteUserCard(new DeleteUserCardRequest() { MallID = request.MallID, AliCardID = request.Biz_Card_No, AlipayUID = request.AlipyUID });
            }
            return res;
        }

        /// <summary>
        /// 支付宝用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserAuthCancelNotify(AlipayUserAuthCancelNotifyRequest request)
        {
            var res = new ResponseModel();
            // TODO：增加用户自动积分授权取消处理方法调用
            await AliPayCardService.DelAutoIntegralAuth(new DelAliPayAutoIntegralAuthRequest()
            {
                MallID = request.MallID,
                OpenID = request.OpenID,
                AppID = request.AppID,
            });
            return res;
        }
    }
}
