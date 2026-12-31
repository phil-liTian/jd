using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Coupon;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Coupon
{
    /// <summary>
    /// 卡券核销 service
    /// </summary>
    public class CouponUseService
    {
        #region GetInstance
        private static Lazy<CouponUseService> _lazy = new Lazy<CouponUseService>(() => { return new CouponUseService(); });
        public static CouponUseService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CouponUseService() { }
        #endregion

        #region Init
        /// <summary>
        /// 第三方开发者商户编号--异步仓储
        /// </summary>
        private ThirdPartyShopCodeRepositoryAsync tpscRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRepRedAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        #endregion

        #region 券核销接口

        /// <summary>
        /// 券核销接口【多券核销接口】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<BatchUseByVCodesModel>> BatchUseByVCodes(BatchUseByVCodesParam request, CheckAPIAuthority basicInfo)
        {
            APIResponse<BatchUseByVCodesModel> response = new APIResponse<BatchUseByVCodesModel>();

            #region 基础参数校验
            if (request == null || request.UseInfoList == null || request.UseInfoList.Count == 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            if (!request.McShopID.HasValue) { request.McShopID = 0; }
            #endregion

            #region 核销方验证及根据DevShopID获取McShopID
            var checkVerifiResponse = await CheckVerification(basicInfo, request.Verification, request.McShopID, request.DevShopID, request.CrmShopID);
            if (checkVerifiResponse.Code != (int)ClientCode.Success)
            {
                response.Code = checkVerifiResponse.Code;
                response.Message = checkVerifiResponse.Message;
                return response;
            }
            request.McShopID = checkVerifiResponse.Data;
            #endregion

            #region 调用卡券批量核销开放平台券接口
            var batchUseRequest = Mc.Util.ModelConverter.ConvertObject<BatchUseByVCodesParam, Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam>(request);
            batchUseRequest.MallID = basicInfo.MallID;
            batchUseRequest.OperatorID = basicInfo.DevID;
            batchUseRequest.OperatorName = basicInfo.DevName;
            var batchUseResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.BatchUseCoupon_CanNotUsePark_OP(batchUseRequest);
            #endregion

            #region 结果集拼接
            response.Code = CouponTools.ConvervAPICode((int)batchUseResponse.Code);
            response.Message = batchUseResponse.Message;
            response.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel, BatchUseByVCodesModel>(batchUseResponse.Data);
            if (response.Data != null)
            {
                response.Data.DevShopID = await GetDevShopID(basicInfo, response.Data.McShopID, response.Data.DevShopID);
            }
            #endregion

            return response;
        }

        /// <summary>
        /// 券核销接口【单券核销接口】
        /// </summary>
        /// <param name="param"></param>
        /// <param name="basicInfo"></param>
        /// <param name="canUseParkingTicket">是否可以使用“停车券”类型的卡券（true：可以使用）</param>
        /// <returns></returns>
        public async Task<APIResponse<UseByVCodeModel>> UseByVCode(UseByVCodeParam param, CheckAPIAuthority basicInfo, bool canUseParkingTicket = false)
        {
            var result = new APIResponse<UseByVCodeModel>();

            #region 基础参数校验
            if (string.IsNullOrWhiteSpace(param.VCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            if (!param.McShopID.HasValue) { param.McShopID = 0; }
            #endregion

            #region 核销方验证及根据DevShopID获取McShopID
            var checkVerifiResponse = await CheckVerification(basicInfo, param.Verification, param.McShopID, param.DevShopID, param.CrmShopID);
            if (checkVerifiResponse.Code != (int)ClientCode.Success)
            {
                result.Code = checkVerifiResponse.Code;
                result.Message = checkVerifiResponse.Message;
                return result;
            }
            param.McShopID = checkVerifiResponse.Data;
            #endregion

            //#region 验证核销方
            //switch (param.Verification)
            //{
            //    case 2:
            //        break;
            //    case 3:
            //        if (param.McShopID < 1 && string.IsNullOrWhiteSpace(param.DevShopID) && string.IsNullOrWhiteSpace(param.CrmShopID))
            //        {
            //            result.Code = (int)ClientCode.ParamsError;
            //            result.Message = ClientCode.ParamsError.Description();
            //            result.Data = null;
            //            return result;
            //        }
            //        break;
            //    default:
            //        result.Code = (int)ClientCode.ParamsError;
            //        result.Message = ClientCode.ParamsError.Description();
            //        result.Data = null;
            //        return result;
            //}

            //#endregion

            //var CouponParam = Mc.Util.ModelConverter.ConvertObject<UseByVCodeParam, Mc.CardVoucher.ContractModel.DTO.OpenAPI.UseCouponParam>(param);
            var CouponParam = Mc.Util.ModelConverter.ConvertObject<UseByVCodeParam, Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponParam>(param);
            CouponParam.MallID = basicInfo.MallID;
            CouponParam.OperatorID = basicInfo.DevID;
            CouponParam.OperatorName = basicInfo.DevName;

            //if (CouponParam.McShopID < 1 && !string.IsNullOrEmpty(CouponParam.DevShopID))
            //{
            //    var TPSC = await tpscRepAsync.Get(basicInfo.MallID, basicInfo.DevID, CouponParam.DevShopID);
            //    if (TPSC == null)
            //    {
            //        result.Code = (int)ClientCode.ShopCodeError;
            //        result.Message = ClientCode.ShopCodeError.Description();
            //        return result;
            //    }

            //    CouponParam.McShopID = TPSC.ShopID;
            //}

            Mc.Coupon.API.ContractModel.APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponModel> CouponResult = null;
            if (canUseParkingTicket)
            {
                CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.UseCoupon_OP(CouponParam);
            }
            else
            {
                CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.UseCoupon_CanNotUsePark_OP(CouponParam);
            }
            result.Code = CouponTools.ConvervAPICode((int)CouponResult.Code);
            result.Message = CouponResult.Message;
            result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponModel, UseByVCodeModel>(CouponResult.Data);
            if (result.Data != null && result.Code == 1)
            {
                result.Data.DevShopID = await GetDevShopID(basicInfo, result.Data.McShopID, result.Data.DevShopID);
            }

            return result;
        }

        /// <summary>
        /// 根据猫酷商户ID，获取其对应的开放商户编号
        /// </summary>
        /// <param name="basicInfo"></param>
        /// <param name="mcShopID"></param>
        /// <param name="devShopID"></param>
        /// <returns></returns>
        private async Task<string> GetDevShopID(CheckAPIAuthority basicInfo, long mcShopID, string devShopID)
        {
            ThirdPartyShopCode TPSC = null;
            if (mcShopID > 0 && string.IsNullOrEmpty(devShopID))
            {
                TPSC = await tpscRepAsync.Get(basicInfo.MallID, basicInfo.DevID, mcShopID);
            }

            if (TPSC != null)
            {
                devShopID = TPSC.ThirdPartyCode;
            }

            return devShopID;
        }

        /// <summary>
        /// 核销方检查
        /// </summary>
        /// <param name="verification">核销方</param>
        /// <param name="mcShopID">猫酷商场ID</param>
        /// <param name="devShopID">配置的开发商场ID</param>
        /// <param name="crmShopID">商户自定义编号</param>
        /// <returns></returns>
        private async Task<APIResponse<long>> CheckVerification(CheckAPIAuthority basicInfo, int verification, long? mcShopID, string devShopID, string crmShopID)
        {
            APIResponse<long> response = new APIResponse<long>() { Code = (int)ClientCode.Success };

            #region 核销方校验
            switch (verification)
            {
                case 2:
                    break;
                case 3:
                    if (mcShopID < 1 && string.IsNullOrWhiteSpace(devShopID) && string.IsNullOrWhiteSpace(crmShopID))
                    {
                        response.Code = (int)ClientCode.ParamsError;
                        response.Message = ClientCode.ParamsError.Description();
                        return response;
                    }
                    break;
                default:
                    response.Code = (int)ClientCode.ParamsError;
                    response.Message = ClientCode.ParamsError.Description();
                    return response;
            }
            #endregion

            #region 如果使用devShopID，则获取其对应的McShopID
            response.Data = mcShopID.Value;
            if (mcShopID < 1 && !string.IsNullOrEmpty(devShopID))
            {
                var TPSC = await tpscRepAsync.Get(basicInfo.MallID, basicInfo.DevID, devShopID);
                if (TPSC == null)
                {
                    response.Code = (int)ClientCode.ShopCodeError;
                    response.Message = ClientCode.ShopCodeError.Description();
                    return response;
                }

                response.Data = TPSC.ShopID;
            }
            #endregion

            return response;
        }

        #endregion

        #region 券核销检查接口

        /// <summary>
        /// 券核销检查接口
        /// </summary>
        /// <param name="canUseParkingTicket">是否可以使用“停车券”类型的卡券（true：可以使用）</param>
        /// <returns></returns>
        public async Task<APIResponse<CheckByVCodeModel>> CheckByVCode(CheckByVCodeParam param, CheckAPIAuthority basicInfo, bool canUseParkingTicket = false)
        {
            #region 初始化

            var result = new APIResponse<CheckByVCodeModel>();
            if (string.IsNullOrWhiteSpace(param.VCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            if (!param.McShopID.HasValue)
            {
                param.McShopID = 0;
            }

            #endregion

            #region 获取商户数据

            Mc.Mall.Entity.Shop shop = null;
            if (param.McShopID.Value > 0)
            {
                shop = await shopRepRedAsync.Get(basicInfo.MallID, param.McShopID.Value);
                if (shop == null)
                {
                    result.Code = (int)ClientCode.McShopIDError;
                    result.Message = ClientCode.McShopIDError.Description();
                    result.Data = null;
                    return result;
                }
            }

            if (shop == null && !string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                shop = await shopRepRedAsync.Get(basicInfo.MallID, param.CrmShopID);
                if (shop == null)
                {
                    result.Code = (int)ClientCode.CrmShopIDError;
                    result.Message = ClientCode.CrmShopIDError.Description();
                    result.Data = null;
                    return result;
                }
            }

            if (shop == null && !string.IsNullOrWhiteSpace(param.DevShopID))
            {
                var tpsc = await tpscRepAsync.Get(basicInfo.MallID, basicInfo.DevID, param.DevShopID);
                if (tpsc == null)
                {
                    result.Code = (int)ClientCode.DevShopIDError;
                    result.Message = ClientCode.DevShopIDError.Description();
                    result.Data = null;
                    return result;
                }
                shop = new Mc.Mall.Entity.Shop();
                shop.ID = tpsc.ShopID;
            }

            shop = (shop == null) ? new Mc.Mall.Entity.Shop() : shop;

            #endregion

            var couponRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam() { MallID = basicInfo.MallID, ShopID = shop.ID, VCode = param.VCode };
            Mc.Coupon.API.ContractModel.OpenAPIResponse<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel> CouponResult = null;
            if (canUseParkingTicket)
            {
                CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByVCode_OP(couponRequest);
            }
            else
            {
                CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByVCode_CanNotUsePark_OP(couponRequest);
            }

            result.Code = (int)CouponResult.Code;
            result.Message = CouponResult.Message;
            result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel, CheckByVCodeModel>(CouponResult.Data);
            if (result.Data != null)
            {
                result.Data.UseTiem = result.Data.UseTime;   //冗余，兼容老的玩法
                result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, result.Data.Mobile);
            }

            return result;
        }

        #endregion
    }
}
