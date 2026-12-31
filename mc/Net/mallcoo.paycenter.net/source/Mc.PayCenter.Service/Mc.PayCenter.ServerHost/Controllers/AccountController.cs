using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 支付渠道用户的身份判断
    /// </summary>
    [Route("[controller]/[action]")]
    public class AccountController : ApiControllerBase
    {
        private IAccountService accountService;

        public AccountController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            accountService = ObjectFactory.GetInstance<IAccountService>(_services);
        }

        

        /// <summary>
        /// 获取开通渠道账户需要的参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AccountSignResult>> GetSignParams(AccountSignRequest request)
        {
            return await accountService.GetSignParams(request);
        }

        /// <summary>
        /// 查询当前人是否签约
        /// 注意渠道那边签约大多可以手动解约，解约之后，支付中心的数据可能会不准，尽量不要做强业务工作
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AccountCheckSignResult>> CheckSign(AccountCheckSignRequest request)
        {
            return await accountService.CheckSign(request);
        }

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<AccountSignCallbackResult>> SignCallback(AccountSignCallbackRequest request)
        {
            return await accountService.SignCallback(request);
        }


        /// <summary>
        /// 验证渠道token是否有效
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpGet]
        [HttpPost]
        public string CheckChannelTokenEffect()
        {
            return "";
        }
    }
}
