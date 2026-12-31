using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Controllers;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Areas.Custom.Controllers
{
    [Route("TD/[controller]/[action]")]
    public class WeixinMemberController : BaseApiController
    {
        private readonly IWeixinMemberService _wxMemberService;
        public WeixinMemberController() => _wxMemberService = new WeixinMemberService();


        /// <summary>
        /// 1.1 微信会员卡登录(通过AuthCode)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2(WxMemberLoginRequestV2 request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }

            return await _wxMemberService.LoginV2Async(request.WithMiniAppID(Request.GetMiniAppID()),isTd:true);
        }

        /// <summary>
        /// 1.2 微信会员卡注册开卡(通过AuthCode)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2(WxMemberOpenCardRequestV2 request)
            => await _wxMemberService.OpenOrBindCardV2Async(request.WithMiniAppID(Request.GetMiniAppID()),isTd:true);

    }
}