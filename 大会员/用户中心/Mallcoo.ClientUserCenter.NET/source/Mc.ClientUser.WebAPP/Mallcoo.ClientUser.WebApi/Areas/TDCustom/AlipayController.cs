using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Controllers;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Areas.Custom.Controllers
{
    [Route("TD/[controller]/[action]")]
    public class AlipayController : BaseApiController
    {
        private readonly IAlipayService _alipayService;
        public AlipayController() => _alipayService = new AlipayService();

        /// <summary>
        /// 1.1 普通商场支付宝登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> Login(AlipayLoginRequest request)
            => await _alipayService.LoginAsync(request,isTd:true);

        /// <summary>
        /// 6. 注册即登录（经典开卡）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> RegisterIsLogin(AlipayRegisterIsLoginRequest request)
            => await _alipayService.RegisterIsLoginAsync(request, isTd: true);
    }
}