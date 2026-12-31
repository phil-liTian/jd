using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Yunshanfu.Controllers
{
    /// <summary>
    /// 云闪付
    /// </summary>
    public class YunshanfuNotifyController : BaseApiController
    {
        /// <summary>
        /// 云闪付删卡回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> YunshanfuUserCardNotify(YunshanfuUserCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.Yunshanfu);

            await observer.DeleteUserCard(new DeleteUserCardRequest() { MallID = request.MallID, AliCardID = request.CardNo, AlipayUID = request.OpenID });

            return res;
        }

        /// <summary>
        /// 云闪付用户取消授权通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserAuthCancelNotify(YunshanfuUserAuthCancelNotifyRequest request)
        {
            return await YunShanFuCardService.CancelAsync(request);
        }
    }
}
