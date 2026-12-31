using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.Coupon;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V4.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Basic;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V4
{
    /// <summary>
    /// 券投放相关接口V4
    /// </summary>
    [Route("Coupon/PutIn/v4")]
    public class PutInV4Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券服务
        /// </summary>
        private static CouponPutInService couponService = new CouponPutInService();

        #endregion

        /// <summary>
        /// 获取所有券规则与对应投放库存信息接口 单日1500
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAll/")]
        public async Task<APIResponse<List<GetPutInPageModel>>> GetPutInPage([FromBody]GetPutInAllParam param)
        {
            APIResponse<List<GetPutInPageModel>> result = new APIResponse<List<GetPutInPageModel>>();

            #region 基础参数校验
            if (param == null || param.PageIndex < 1 || param.PageSize > 100)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await couponService.GetPutInPage(param, basicInfo);
        }
    }
}
