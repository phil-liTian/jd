using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MP;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.MP.Controllers.V1
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("MpUser/BaseInfo/v1")]
    public class MpBaseInfoController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static MpOAuthService mpoauthService = new MpOAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 第三方开发者商户编号相关操作服务
        /// </summary>
        private static ThirdPartyShopCodeService tpscService = new ThirdPartyShopCodeService();

        #endregion

        #region 通过token获取用户信息接口

        /// <summary>
        /// 获取用户信息接口[通过token] 没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByToken/")]
        public async Task<APIResponse<GetMpUserByTokenModel>> GetUserByToken([FromBody]GetMpUserByTokenParam param)
        {
            var result = new APIResponse<GetMpUserByTokenModel>();
            result.Data = new GetMpUserByTokenModel();
            if (string.IsNullOrWhiteSpace(param.UserToken))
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

            //检查UserToken的正确性
            var checkResult = await authService.CheckMpToken(param.UserToken);
            if (checkResult.Code != (int)ClientCode.Success)
            {
                result.Code = (int)checkResult.Code;
                result.Message = checkResult.Message;
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await mpoauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息            
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(checkResult.Data.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            //获取商家id和第三方商户代码
            if (cmsUser.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser && cmsUser.ShopIDList != null && cmsUser.ShopIDList.Count > 0)
            {
                var third = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, cmsUser.ShopIDList.First());
                if (third != null)
                {
                    result.Data.McShopID = third.ShopID;
                    result.Data.DevShopID = third.ThirdPartyCode;
                }
            }
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.Company = cmsUser.Company;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.UserToken = param.UserToken;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

        #region 通过用户ID获取用户信息

        /// <summary>
        /// 通过用户ID获取用户信息 没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetMpUserByOpenUserIDModel>> GetUserByOpenUserID([FromBody]GetMpUserByOpenUserIDParam param)
        {
            var result = new APIResponse<GetMpUserByOpenUserIDModel>();
            result.Data = new GetMpUserByOpenUserIDModel();
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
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

            //查询用户是否存在
            var ou = await mpoauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(ou.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            //获取商家id和第三方商户代码
            if (cmsUser.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser && cmsUser.ShopIDList != null && cmsUser.ShopIDList.Count > 0)
            {
                var third = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, cmsUser.ShopIDList.First());
                if (third != null)
                {
                    result.Data.McShopID = third.ShopID;
                    result.Data.DevShopID = third.ThirdPartyCode;
                }
            }
            result.Code = (int)ClientCode.Success;
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.Company = cmsUser.Company;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

    }
}
