using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 用户签约接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class UserSignController : ApiControllerBase
    {

        readonly ICmbSignService _cmbService;
        public UserSignController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _cmbService = ObjectFactory.GetInstance<ICmbSignService>(_services);
        }


        [HttpPost]
        public async Task<PayResponse<UserSignResponse>> Sign(UserSignRequest request)
        {
            return await _cmbService.GetSignHtml(request);
        }

        /// <summary>
        /// 查询用户是否已经签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CmbCheckSignResponse>> CmbCheckSign(CmbCheckSignRequest request)
        {
            return await _cmbService.CheckSign(request);
        }
        /// <summary>
        /// 关闭支付协议的免密支付功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CloseNoSecPayResponse>> CloseNoSecPayAction(CloseNoSecPayRequest request)
        {
            return await _cmbService.CloseNoSecPayAction(request);
        }
        /// <summary>
        /// 招行免密支付签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<UserSignResponse>> NoSecSign(UserSignRequest request)
        {
            return await _cmbService.GetNoSecSignHtml(request);
        }
    }
}
