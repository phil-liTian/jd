using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP;
using Mc.CardVoucher.MP.Service.Info;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 配置Controller
    /// </summary>
    public class ConfigController : BaseController
    {

        #region Switch开关配置
        /// <summary>
        /// 新增一条指定的 Switch 开关配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Result> AddSwitchConfig(SwitchConfigRequest request)
        {
            return await CouponDbSwitchService.GetInstance.AddConfig(request);
        }

        /// <summary>
        /// 修改一条指定的 Switch 开关配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Result> UpdateSwitchConfig(SwitchConfigRequest request)
        {
            return await CouponDbSwitchService.GetInstance.UpdateConfig(request);
        }
        #endregion
    }
}
