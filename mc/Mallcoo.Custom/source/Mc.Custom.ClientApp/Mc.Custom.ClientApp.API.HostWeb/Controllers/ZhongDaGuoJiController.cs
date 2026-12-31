using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.ZhongDaGuoJi;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 中大国际定制接口
    /// </summary>
    public class ZhongDaGuoJiController : BaseApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CouponExchangeRuleModel>> QueryCouponExchangeRule(ZhongDaGuoJiCouponRequest request)
        {
            return await GetResult(ZhongDaGuoJiService.QueryCouponExchangeRule, request);
        }

        /// <summary>
        /// 查询会员券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ZhongDaGuoJiCouponModel>>> QueryCouponsList(ZhongDaGuoJiCouponRequest request)
        {
            request.UID = UID;
            return await GetResult(ZhongDaGuoJiService.QueryCouponsList, request);
        }

        /// <summary>
        /// 积分兑换券预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> PreparePointExchangeCoupon(ZhongDaGuoJiCouponRequest request)
        {
            request.UID = UID;
            return await GetResult(ZhongDaGuoJiService.PreparePointExchangeCoupon, request);
        }

        /// <summary>
        /// 积分兑换券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> PointExchangeCoupon(ZhongDaGuoJiCouponRequest request)
        {
            request.UID = UID;
            return await GetResult(ZhongDaGuoJiService.PointExchangeCoupon, request);
        }
    }
}
