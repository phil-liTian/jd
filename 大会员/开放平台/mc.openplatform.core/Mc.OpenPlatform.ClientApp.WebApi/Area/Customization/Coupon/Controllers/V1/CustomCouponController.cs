using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Coupon.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Coupon.Param;
using Mc.OpenPlatform.ClientApp.Service.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V1;
using Mc.OpenPlatform.ClientApp.Business;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Coupon.Controllers.V1
{
    /// <summary>
    /// 定制券接口
    /// </summary>
    [Route("Customization/Coupon/CustomCoupon/v1")]
    public class CustomCouponController : BaseController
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

        /// <summary>
        /// 券核销接口 最近三个月没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckAndUse/ByVCode/")]
        public async Task<APIResponse<CheckAndUseByVCodeModel>> CheckAndUseByVCode([FromBody]CheckAndUseByVCodeParam param)
        {
            #region 初始化

            var result = new APIResponse<CheckAndUseByVCodeModel>();
            if (string.IsNullOrWhiteSpace(param.VCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            if (!param.McShopID.HasValue)
            {
                param.McShopID = 0;
            }

            #endregion

            #region 检查并核销逻辑
            #region 获取商户数据

            Mc.Mall.Entity.Shop shop = null;
            if (param.McShopID > 0)
            {
                shop = await shopService.Get(BasicInfo.MallID, param.McShopID.Value);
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
                shop = await shopService.Get(BasicInfo.MallID, param.CrmShopID);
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
                var tpsc = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, param.DevShopID);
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

            var CouponCheckResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByVCode_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam() { MallID = BasicInfo.MallID, ShopID = shop.ID, VCode = param.VCode });
            //券检查通过
            if (CouponCheckResult.Code == Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success)
            {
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

                //代金券判断
                if (CouponCheckResult.Data.CouponType == 1)
                {
                    if (param.Amount.HasValue)
                    {
                        if (param.Amount.Value < CouponCheckResult.Data.Deductible)
                        {
                            result.Code = (int)ClientCode.Fail;
                            result.Message = "消费金额未满足抵扣条件";
                            result.Data = null;
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = (int)ClientCode.ParamsError;
                        result.Message = ClientCode.ParamsError.Description();
                        result.Data = null;
                        return result;
                    }
                }

                #region 验证核销方
                switch (param.Verification)
                {
                    case 2:
                        break;
                    case 3:
                        if (param.McShopID < 1 && string.IsNullOrWhiteSpace(param.DevShopID) && string.IsNullOrWhiteSpace(param.CrmShopID))
                        {
                            result.Code = (int)ClientCode.ParamsError;
                            result.Message = ClientCode.ParamsError.Description();
                            result.Data = null;
                            return result;
                        }
                        break;
                    default:
                        result.Code = (int)ClientCode.ParamsError;
                        result.Message = ClientCode.ParamsError.Description();
                        result.Data = null;
                        return result;
                }

                #endregion

                var CouponParam = Mc.Util.ModelConverter.ConvertObject<UseByVCodeParam, Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponParam>(new UseByVCodeParam()
                {
                    Verification = param.Verification,
                    VCode = param.VCode,
                    McShopID = param.McShopID,
                    CrmShopID = param.CrmShopID,
                    DevShopID = param.DevShopID,
                    POSID = param.POSID,
                    TradeSerialNo = param.TradeSerialNo,
                    OrderNo = param.OrderNo,
                    ThirdOperator = param.ThirdOperator
                });
                CouponParam.MallID = BasicInfo.MallID;
                CouponParam.OperatorID = BasicInfo.DevID;
                CouponParam.OperatorName = BasicInfo.DevName;

                if (CouponParam.McShopID < 1 && !string.IsNullOrEmpty(CouponParam.DevShopID))
                {
                    var TPSC = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, CouponParam.DevShopID);
                    if (TPSC == null)
                    {
                        result.Code = (int)ClientCode.ShopCodeError;
                        result.Message = ClientCode.ShopCodeError.Description();
                        return result;
                    }

                    CouponParam.McShopID = TPSC.ShopID;
                }

                //var CouponResutl = await Mc.CardVoucher.Service.Client.CouponOpenAPIClient.GetInstance.UseCoupon(CouponParam);
                var CouponResutl = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.UseCoupon_OP(CouponParam);
                result.Code = CouponTools.ConvervAPICode((int)CouponResutl.Code);
                result.Message = CouponResutl.Message;
                result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.UseCouponModel, CheckAndUseByVCodeModel>(CouponResutl.Data);
                if (result.Data != null && CouponResutl.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    ThirdPartyShopCode TPSC = null;
                    if (result.Data.McShopID > 0)
                    {
                        TPSC = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, result.Data.McShopID);
                    }

                    if (TPSC != null)
                    {
                        result.Data.DevShopID = TPSC.ThirdPartyCode;
                    }
                }
            }
            else
            {
                result.Code = (int)CouponCheckResult.Code;
                result.Message = CouponCheckResult.Message;
            }
            return result;
            #endregion

            #region 调用原有券接口实现 无法成功
            //var codeController = new CodeController();
            //var checkResult = await codeController.CheckByVCode(new CheckByVCodeParam()
            //{
            //    //Header = param.Header,
            //    VCode = param.VCode,
            //    CrmShopID = param.CrmShopID,
            //    DevShopID = param.DevShopID,
            //    McShopID = param.McShopID
            //});
            //if (checkResult.Code == 1 || checkResult.Data == null)
            //{
            //    //代金券
            //    if (checkResult.Data.CouponType == 1)
            //    {
            //        if (param.Amount.HasValue)
            //        {
            //            if (param.Amount.Value < checkResult.Data.Deductible)
            //            {
            //                result.Code = (int)ClientCode.Fail;
            //                result.Message = "消费金额未满足抵扣条件";
            //                result.Data = null;
            //                return result;
            //            }
            //        }
            //        else
            //        {
            //            result.Code = (int)ClientCode.ParamsError;
            //            result.Message = ClientCode.ParamsError.Description();
            //            result.Data = null;
            //            return result;
            //        }
            //    }

            //    //核销
            //    var useResult = await codeController.UseByVCode(new UseByVCodeParam()
            //    {
            //        //Header = param.Header,
            //        VCode = param.VCode,
            //        Verification = param.Verification,
            //        TradeSerialNo = param.TradeSerialNo,
            //        CrmShopID = param.CrmShopID,
            //        DevShopID = param.DevShopID,
            //        McShopID = param.McShopID,
            //        POSID = param.POSID,
            //        OrderNo = param.OrderNo,
            //        ThirdOperator = param.ThirdOperator
            //    });
            //    result.Code = useResult.Code;
            //    result.Message = useResult.Message;
            //    result.Extension = useResult.Extension;
            //    if (useResult.Data != null)
            //    {
            //        result.Data = new CheckAndUseByVCodeModel()
            //        {
            //            Verification = useResult.Data.Verification,
            //            DevShopID = useResult.Data.DevShopID,
            //            CrmShopID = useResult.Data.CrmShopID,
            //            McShopID = useResult.Data.McShopID,
            //            POSID = useResult.Data.POSID,
            //            OrderNo = useResult.Data.OrderNo,
            //            ThirdOperator = useResult.Data.ThirdOperator,
            //            TradeSerialNo = useResult.Data.TradeSerialNo,
            //            OperatorTime = useResult.Data.OperatorTime
            //        };
            //    }
            //    return result;
            //}
            //else
            //{
            //    result.Code = checkResult.Code;
            //    result.Message = checkResult.Message;
            //    result.Data = null;
            //    result.Extension = checkResult.Extension;
            //    return result;
            //}
            #endregion
        }

        #region 通过券码核销停车券
        /// <summary>
        /// 通过券码核销停车券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ParkingTicket/Use/ByVCode/")]
        public async Task<APIResponse> ParkingTicketUseByVCode([FromBody]GetByVCodeParam param)
        {
            APIResponse response = new APIResponse();

            #region 参数及基础数据验证
            if (param == null || string.IsNullOrWhiteSpace(param.VCode))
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
            #endregion

            var res = await CouponQueryService.GetInstance.GetByVCode(param, basicInfo);

            if (res.Code != 1)
            {
                response.Code = res.Code;
                response.Message = res.Message;
                return response;
            }

            if (res.Data.CouponType != 5)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = "不支持的卡券类型";
                return response;
            }

            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.BasicInfoIsNull.Description();
                return response;
            }

            var res2 = await CouponUseService.GetInstance.UseByVCode(new UseByVCodeParam()
            {
                VCode = param.VCode,
                Verification = 2,
            }, basicInfo, true);

            response.Code = res2.Code;
            response.Message = res2.Message;

            return response;
        }
        #endregion
    }
}
