using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.User;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V1
{    
    /// <summary>
    /// 付费会员信息接口
    /// </summary>
    [Route("User/Vip/v1")]
    public class VipController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 付费会员信息
        /// </summary>
        private static VipService vipService = new VipService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();
        #endregion

        #region 根据手机号/会员卡号查询付费会员身份接口
        /// <summary>
        /// 根据手机号/会员卡号查询付费会员身份接口
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByMobileOrCardNo/")]
        public async Task<APIResponse<GetVipByMobileOrCardModel>> GetByMobileOrCardNo([FromBody]GetVipByMobileOrCardParam param)
        {
            var result = new APIResponse<GetVipByMobileOrCardModel>();
            #region 参数判断
            if (param == null || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            #region 获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            #endregion

            #region 调用Service
            return await vipService.GetVipInfoByMobileOrCard(param: param, mallID: BasicInfo.MallID);
            #endregion
        }
        #endregion

        #region 根据开放平台用户ID查询付费会员信息
        /// <summary>
        /// 根据开放平台用户ID查询付费会员信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetVipByOpenUserIDModel>> GetByOpenUserID([FromBody]GetVipByOpenUserIDParam param)
        {
            var result = new APIResponse<GetVipByOpenUserIDModel>();
            #region 参数判断
            if (param == null || string.IsNullOrEmpty(param.OpenUserID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            #endregion

            #region 查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                return result;
            }
            #endregion

            #region 调用方法
            return await vipService.GetByOpenUserID(mallID: basicInfo.MallID, userID: ou.UserID);
            #endregion

        }
        #endregion

        #region 根据开放平台用户ID传入付费会员权益发放记录
        /// <summary>
        /// 根据开放平台用户ID传入付费会员权益发放记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadRight/ByOpenUserID")]
        public async Task<APIResponse> UploadRightByOpenUserID([FromBody]UploadRightByOpenUserIDParam param)
        {
            var result = new APIResponse();

            #region 参数判断
            if (param==null ||
                string.IsNullOrEmpty(param.TransID) || string.IsNullOrEmpty(param.OpenUserID) || param.PrivilegeID<1 || param.GrantTime<=DateTime.MinValue 
                || !System.Enum.IsDefined(typeof(MemberPro.Enum.PrivilegeGrantChannel), param.GrantChannel)
                || !System.Enum.IsDefined(typeof(MemberPro.Enum.PrivilegeGrantType), param.GrantType))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            #endregion

            #region 查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                return result;
            }
            #endregion

            #region 调用上传记录方法

            var grantContent = "";
            if (!string.IsNullOrEmpty(param.GrantContent))
            {
                grantContent = System.Web.HttpUtility.UrlDecode(param.GrantContent);
            }

            return await vipService.UploadRight(transID: param.TransID, grantChannel: param.GrantChannel, grantType: param.GrantType, privilegeID: param.PrivilegeID
                , grantContent: grantContent, cost: param.Cost, grantTime: param.GrantTime, userID: ou.UserID, mallID: basicInfo.MallID);
            #endregion
        }

        #endregion 

        #region 根据手机号或者会员卡号传入付费会员权益发放记录
        /// <summary>
        /// 根据手机号或者会员卡号传入付费会员权益发放记录
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadRight/ByMobileOrCardNo")]
        public async Task<APIResponse> UploadRightByMobileOrCardNo([FromBody]UploadRightByMobileOrCardNoParam param)
        {
            var result = new APIResponse();

            #region 参数判断
            if (param==null || string.IsNullOrEmpty(param.TransID) || param.PrivilegeID < 1 || param.GrantTime <= DateTime.MinValue 
                ||(string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo))
                || !System.Enum.IsDefined(typeof(MemberPro.Enum.PrivilegeGrantChannel), param.GrantChannel)
                || !System.Enum.IsDefined(typeof(MemberPro.Enum.PrivilegeGrantType), param.GrantType))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            #endregion                       

            #region 调用上传记录方法
            return await vipService.UploadRightByMobileOrCardNo(param:param,mallID:basicInfo.MallID);
            #endregion
        }

        #endregion 
    }
}
