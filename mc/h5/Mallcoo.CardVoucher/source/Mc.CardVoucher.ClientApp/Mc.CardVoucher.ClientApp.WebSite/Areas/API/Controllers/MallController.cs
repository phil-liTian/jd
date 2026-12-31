using Mc.CardVoucher.ClientApp.Service.Shared;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallController : BaseApiController
    {
        private static MallConfigService mcService = new MallConfigService();

        #region 获取商场是否开启口令核销功能
        /// <summary>
        /// 获取商场是否开启口令核销功能
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Mall.ClientApp.Service.ContractModel.ResponseModel<bool>> GetHasPasswordForVerify(long mallID)
        {
            var result = new Mc.Mall.ClientApp.Service.ContractModel.ResponseModel<bool>();
            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            if (mallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var mallConfig = await mcService.Get(mallID);
            if (mallConfig != null)
            {
                result.Data = mallConfig.HasPasswordForVerify;
            }
            else
            {
                result.Data = false;
            }

            return result;
        }
        #endregion
    }
}
