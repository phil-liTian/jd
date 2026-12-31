using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Basic;
using Mc.OpenPlatform.ClientApp.Service.Common;
using Mc.OpenPlatform.ClientApp.Service.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V1
{
    /// <summary>
    /// 券相关接口
    /// </summary>
    [Route("Coupon/v1")]
    public class CouponController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券服务
        /// </summary>
        private static CouponPutInService couponService = new CouponPutInService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 第三方开发者商户编号相关操作服务
        /// </summary>
        private static ThirdPartyShopCodeService tpscService = new ThirdPartyShopCodeService();

        #endregion

        #region 通过用户ID发券接口

        /// <summary>
        /// 通过用户ID发券接口 单日800
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByOpenUserID/")]
        public async Task<APIResponse<List<SendByOpenUserIDModel>>> SendByOpenUserID([FromBody] SendByOpenUserIDParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByOpenUserID(param, basicInfo, true);
        }

        #endregion

        #region 通过手机号码发券接口

        /// <summary>
        /// 通过手机号码发券接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByMobile/")]
        public async Task<APIResponse<List<SendByMobileModel>>> SendByMobile([FromBody] SendByMobileParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByMobile(param, basicInfo, true);
        }

        #endregion

        #region 通过猫酷会员卡号发券

        /// <summary>
        /// 通过猫酷会员卡号发券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByMallCardNo/")]
        public async Task<APIResponse<List<SendByMallCardNoModel>>> SendByMallCardNo([FromBody] SendByMallCardNoParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByMallCardNo(param, basicInfo, true);
        }

        #endregion

        #region 通过手机号码查询可以使用的券接口

        /// <summary>
        /// 通过手机号码查询可以使用的券接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCanUse/ByMobile/")]
        public async Task<APIResponse<GetCanUseByMobileModel>> GetCanUseByMobile([FromBody] GetCanUseByMobileParam param)
        {
            #region 初始化

            var result = new APIResponse<GetCanUseByMobileModel>();
            if (string.IsNullOrWhiteSpace(param.Mobile))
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

            #endregion

            #region 获取用户信息
            //获取用户信息
            var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(
                new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = BasicInfo.MallID,
                    Mobile = CommonService.GetInternationalMobile(param.InternationalMobileCode, param.Mobile)
                });
            if (checkUser.Code != 1)
            {
                result.Code = checkUser.Code;
                result.Message = checkUser.Message;
                result.Data = null;
                return result;
            }
            if (checkUser.Data == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                return result;
            }

            #endregion

            #region 获取商户数据

            Mc.Mall.Entity.Shop shop = null;
            if (param.McShopID > 0)
            {
                shop = await shopService.Get(BasicInfo.MallID, param.McShopID);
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

            //调用卡券接口查询数据
            //var CouponResult = await Mc.CardVoucher.Service.Client.CouponOpenAPIClient.GetInstance.GetCouponByUserAndShop(new CardVoucher.ContractModel.DTO.OpenAPI.Coupon.GetCouponByUserAndShopParam() { MallID = BasicInfo.MallID, MinID = param.MinID, PageSize = param.PageSize, ShopID = shop.ID, UserID = checkUser.Data.ID });
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam() { MallID = BasicInfo.MallID, MinID = param.MinID, PageSize = param.PageSize, ShopID = shop.ID, UserID = checkUser.Data.ID, Type = (CouponCenter.Enum.CardVoucherType)param.CouponType });
            result.Code = (int)CouponResult.Code;
            result.Message = CouponResult.Message;
            //result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            if (CouponResult.Data != null)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            }
            return result;
        }

        #endregion

        #region 通过猫酷会员卡号查询可以使用的券接口

        /// <summary>
        /// 通过猫酷会员卡号查询可以使用的券接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCanUse/ByMallCardNo/")]
        public async Task<APIResponse<GetCanUseByMallCardNoModel>> GetCanUseByMallCardNo([FromBody] GetCanUseByMallCardNoParam param)
        {
            #region 初始化

            var result = new APIResponse<GetCanUseByMallCardNoModel>();
            if (string.IsNullOrWhiteSpace(param.MallCardNo))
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

            #endregion

            #region 获取用户信息

            //获取用户信息
            var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() { new ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = BasicInfo.MallID, ParaType = 3, ParaValue = param.MallCardNo, RefID = param.MallCardNo } } });

            if (checkUser.Code != 1)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            if (checkUser.Data.UserBatchDic.Count != 1 || !checkUser.Data.UserBatchDic.ContainsKey(param.MallCardNo) || checkUser.Data.UserBatchDic[param.MallCardNo] == null || checkUser.Data.UserBatchDic[param.MallCardNo].UserID <= 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                return result;
            }

            var UserID = checkUser.Data.UserBatchDic[param.MallCardNo].UserID;

            #endregion

            #region 获取商户数据

            Mc.Mall.Entity.Shop shop = null;
            if (param.McShopID > 0)
            {
                shop = await shopService.Get(BasicInfo.MallID, param.McShopID);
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

            //调用卡券接口查询数据
            //var CouponResult = await Mc.CardVoucher.Service.Client.CouponOpenAPIClient.GetInstance.GetCouponByUserAndShop(new CardVoucher.ContractModel.DTO.OpenAPI.Coupon.GetCouponByUserAndShopParam() { MallID = BasicInfo.MallID, MinID = param.MinID, PageSize = param.PageSize, ShopID = shop.ID, UserID = UserID });

            //result.Code = (int)CouponResult.Code;
            //result.Message = CouponResult.Message;
            //result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon.GetCouponByUserAndShopModel, GetCanUseByMallCardNoModel>(CouponResult.Data);

            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam() { MallID = BasicInfo.MallID, MinID = param.MinID, PageSize = param.PageSize, ShopID = shop.ID, UserID = UserID, Type = (CouponCenter.Enum.CardVoucherType)param.CouponType });
            result.Code = (int)CouponResult.Code;
            result.Message = CouponResult.Message;
            result.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMallCardNoModel>(CouponResult.Data);
            return result;
        }

        #endregion

        #region 通过crm会员ID查询用户所有券列表(分页)
        /// <summary>
        /// 通过crm会员ID查询用户所有券列表(分页)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPage/ByMemberID/")]
        public async Task<APIResponse<GetPageByMemberIDModel>> GetPageByMemberID([FromBody] GetPageByMemberIDParam param)
        {
            APIResponse<GetPageByMemberIDModel> response = new APIResponse<GetPageByMemberIDModel>();

            #region 参数及基础数据验证
            if (param == null || string.IsNullOrWhiteSpace(param.MemberID) || param.CouponType < 0 || param.UseState < 0 || param.PageSize <= 0 || param.MinID < 0)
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

            response = await CouponQueryService.GetInstance.GetPageByMemberID(param, basicInfo);
            return response;
        }
        #endregion

        #region 通过OpenUserID查询用户所有券列表(分页)
        /// <summary>
        /// 通过OpenUserID查询用户所有券列表(分页)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPage/ByOpenUID/")]
        public async Task<APIResponse<GetPageByOpenUIDModel>> GetPageByOpenUID([FromBody] GetPageByOpenUIDParam param)
        {
            APIResponse<GetPageByOpenUIDModel> response = new APIResponse<GetPageByOpenUIDModel>();

            #region 参数及基础数据验证
            if (param == null || string.IsNullOrWhiteSpace(param.OpenUserID) || param.CouponType < 0 || param.UseState < 0 || param.PageSize <= 0 || param.MinID < 0)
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

            response = await CouponQueryService.GetInstance.GetPageByOpenUID(param, basicInfo);
            return response;
        }
        #endregion

        #region 通过券码获取该券的详细信息【券核销检查】
        /// <summary>
        /// 通过券码获取该券的详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByVCode/")]
        public async Task<APIResponse<GetByVCodeModel>> GetByVCode([FromBody] GetByVCodeParam param)
        {
            APIResponse<GetByVCodeModel> response = new APIResponse<GetByVCodeModel>();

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

            response = await CouponQueryService.GetInstance.GetByVCode(param, basicInfo);
            return response;
        }
        #endregion
    }
}
