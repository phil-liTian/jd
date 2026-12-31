using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 券组合使用
    /// </summary>
    public class CouponComboineController : BaseApiController
    {
        Service.Coupons.CouponComboineService service => new Service.Coupons.CouponComboineService();

        /// <summary>
        /// 券组合核销检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CouponComboineUseCheckResponse> UseCheck(CouponComboineUseCheckRequest request)
        {
            return await service.UseCheck(request);
        }

        /// <summary>
        /// 券组合核销 - 使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CouponComboineUseResponse> Use(CouponComboineUseRequest request)
        {
            return await service.Use(request);
        }

        /// <summary>
        /// 退单接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel> ReturnExecute(CouponComboineUseRequest request)
        {
            return await service.ReturnExecute(request);
        }
    }
}