using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Mc.OpenPlatform.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V1
{
    /// <summary>
    /// 券核销相关接口
    /// </summary>
    [Route("Coupon/Code/v1")]
    public class CodeController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券码相关操作服务
        /// </summary>
        private static CouponCodeService couponCodeService = new CouponCodeService();

        /// <summary>
        /// 第三方开发者商户编号相关操作服务
        /// </summary>
        private static ThirdPartyShopCodeService tpscService = new ThirdPartyShopCodeService();

        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        #endregion

        #region 券核销接口

        /// <summary>
        /// 券核销接口
        /// 注：支持核销“停车券”类型 单日4000
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Use/ByVCode/")]
        public async Task<APIResponse<UseByVCodeModel>> UseByVCode([FromBody]UseByVCodeParam param)
        {
            var result = new APIResponse<UseByVCodeModel>();
            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            result = await CouponUseService.GetInstance.UseByVCode(param, BasicInfo, true);
            return result;
        }

        /// <summary>
        /// 券核销接口 没有访问
        /// 注：不支持核销“停车券”类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Use/ByVCode/Standard")]
        public async Task<APIResponse<UseByVCodeModel>> UseByVCode_CanNotUsePark([FromBody]UseByVCodeParam param)
        {
            var result = new APIResponse<UseByVCodeModel>();
            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            result = await CouponUseService.GetInstance.UseByVCode(param, BasicInfo, false);
            return result;
        }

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
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0 || param.ChangePlatform == 0)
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

            return await couponCodeService.CancelUse(param, BasicInfo);
        }

        #endregion

        #region 券核销检查接口

        /// <summary>
        /// 券核销检查接口 单日5000
        /// 注：支持核销“停车券”类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/ByVCode/")]
        public async Task<APIResponse<CheckByVCodeModel>> CheckByVCode([FromBody]CheckByVCodeParam param)
        {
            var result = new APIResponse<CheckByVCodeModel>();

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            result = await CouponUseService.GetInstance.CheckByVCode(param, BasicInfo, true);

            return result;
        }

        /// <summary>
        /// 券核销检查接口
        /// 注：不支持核销“停车券”类型
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/ByVCode/Standard")]
        public async Task<APIResponse<CheckByVCodeModel>> CheckByVCode_CanNotUsePark([FromBody]CheckByVCodeParam param)
        {
            var result = new APIResponse<CheckByVCodeModel>();

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            result = await CouponUseService.GetInstance.CheckByVCode(param, BasicInfo, false);

            return result;
        }

        #endregion

        #region 券作废（领取撤销）接口
        /// <summary>
        /// 券作废（领取撤销）接口
        /// </summary>
        /// <param name="param">传入参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("CancelSend/")]
        public async Task<APIResponse<CancelSendModel>> CancelSend([FromBody] CancelSendParam param)
        {
            var response = new APIResponse<CancelSendModel>();
            if (param == null || string.IsNullOrWhiteSpace(param.BussinessID))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                return response;
            }
            response = await couponCodeService.CancelSend(param, basicInfo);
            return response;
        }
        #endregion 券作废（领取撤销）接口

        #region 导入第三方券码接口
        /// <summary>
        /// 上传第三方券码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ThirdVCode/BatchAdd/")]
        public async Task<APIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAdd([FromBody]ThirdVCodeBatchAddParam request)
        {
            var response = new APIResponse<ThirdVCodeBatchAddModel>();
            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                return response;
            }

            response = await couponCodeService.ThirdVCodeBatchAdd(request, basicInfo);

            return response;
        }
        #endregion 导入第三方券码接口

        #region 根据券码批量查询券状态接口
        /// <summary>
        /// 根据券码批量查询券状态接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetBatchUseState/ByVCode/")]
        public async Task<APIResponse<List<GetBatchUseStateByVCodeModel>>> GetBatchUseStateByVCode([FromBody]GetBatchUseStateByVCodeParam request)
        {
            APIResponse<List<GetBatchUseStateByVCodeModel>> response = new APIResponse<List<GetBatchUseStateByVCodeModel>>();

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                return response;
            }

            response = await couponCodeService.GetBatchUseStateByVCode(request, basicInfo);

            return response;
        }
        #endregion

        #region 券冻结/解冻接口
        /// <summary>
        /// 券冻结/解冻接口
        /// </summary>
        /// <param name="param">接口参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("FreezeAndThaw/")]
        public async Task<APIResponse<FreezeAndThawModel>> FreezeAndThaw([FromBody]FreezeAndThawParam param)
        {
            var response = new APIResponse<FreezeAndThawModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                return response;
            }

            response = await couponCodeService.FreezeAndThaw(param, basicInfo);
            return response;
        }
        #endregion 券冻结/解冻接口

    }
}
