using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Coupon;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V2
{
    /// <summary>
    /// 券核销、作废相关接口
    /// </summary>
    [Route("Coupon/Code/v2")]
    public class CodeV2Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券码相关操作服务
        /// </summary>
        private static CouponCodeService couponCodeService = new CouponCodeService();

        #endregion

        #region 核销撤销接口
        /// <summary>
        /// 核销撤销接口 没有访问
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelUse/")]
        public async Task<APIResponse<CancelUseModel>> CancelUse([FromBody]CancelUseParam param)
        {
            var result = new APIResponse<CancelUseModel>();
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            return await couponCodeService.CancelUseV2(param, BasicInfo);
        }
        #endregion

        #region 券核销接口
        /// <summary>
        /// 券核销接口
        /// 注：不支持核销“停车券”类型 没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("BatchUse/ByVCodes/Standard")]
        public async Task<APIResponse<BatchUseByVCodesModel>> BatchUseByVCodes_CanNotUsePark([ModelBinder(BinderType = typeof(Util.CustomJsonModelBinder))] BatchUseByVCodesParam param)
        {
            var response = new APIResponse<BatchUseByVCodesModel>();
            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                response.Data = null;
                return response;
            }

            response = await CouponUseService.GetInstance.BatchUseByVCodes(param, basicInfo);
            return response;
        }
        #endregion
    }
}
