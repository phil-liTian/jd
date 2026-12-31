using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Common;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("User/BaseInfo/v1")]
    public class BaseInfoController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        #endregion

        #region 通过token获取用户信息接口

        /// <summary>
        /// 获取用户信息接口[通过token]
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByToken/")]
        public async Task<APIResponse<GetUserByTokenModel>> GetUserByToken([FromBody]GetUserByTokenParam param)
        {
            var result = new APIResponse<GetUserByTokenModel>();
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
            var checkResult = await authService.CheckToken(param.UserToken);
            if (checkResult.Code != (int)ClientCode.Success)
            {
                result.Code = (int)checkResult.Code;
                result.Message = checkResult.Message;
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = checkResult.Data.UserID });

            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetUserByTokenModel>>(UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message));
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new GetUserByTokenModel();
            result.Data.OpenUserID = ou.OpenUserID;
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.Expires = checkResult.Data.EndTime;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;

            return result;
        }

        #endregion

        #region 通过用户ID获取用户信息

        /// <summary>
        /// 通过用户ID获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetUserByOpenUserIDModel>> GetUserByOpenUserID([FromBody]GetUserByOpenUserIDParam param)
        {
            var result = new APIResponse<GetUserByOpenUserIDModel>();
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
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ou.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetUserByOpenUserIDModel>>(UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message));            
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new GetUserByOpenUserIDModel();
            result.Data.OpenUserID = ou.OpenUserID;
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;

            return result;
        }

        #endregion

        #region 新增用户接口

        /// <summary>
        /// 新增用户接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Add/")]
        public async Task<APIResponse<string>> AddUser([FromBody]AddUserParam param)
        {
            var result = new APIResponse<string>();

            if (!Mc.Util.Verifyer.IsMobile(param.Mobile) || param.Password.Length < 6 || param.Password.Length > 20)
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

            var apiParam = new ClientUser.Service.ContractModel.UserPostRequestV2();
            apiParam.UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel();
            apiParam.UserPostCModel.DataSource = Mc.Mall.Enum.DataSource.Web;
            apiParam.UserPostCModel.MallID = BasicInfo.MallID;
            apiParam.UserPostCModel.NewPwd = param.Password;
            apiParam.UserPostCModel.NickName = param.NickName;
            apiParam.UserPostCModel.Avatar = param.Avatar;
            apiParam.UserPostCModel.Mobile = param.Mobile;

            var apiResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserForOpenAsync(apiParam);

            if (apiResult.Code == 314)
            {
                result.Code = (int)ClientCode.UserPhoneIsRegistered;
                result.Message = ClientCode.UserPhoneIsRegistered.Description();
                return result;
            }

            if (apiResult.Code != 1)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = apiResult.Message;
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(apiResult.Data, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = BasicInfo.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = apiResult.Data;
                ou.DeveloperInfoID = BasicInfo.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = ou.OpenUserID;
            return result;
        }

        #endregion

        #region 通过手机号给会员打标签

        /// <summary>
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddTag")]
        public async Task<APIResponse> AddMemberTag([FromBody]AddMemberTagParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (string.IsNullOrEmpty(param.Mobile) || param.TagIDList==null || !param.TagIDList.Any())
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
            {
                MallID= basicInfo.MallID,
                MemberTagIDList =param.TagIDList,
                Mobile = param.Mobile,
                Remark= HttpUtility.UrlDecode(param.Desc, System.Text.Encoding.UTF8)
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = (int)response.Code;
                result.Message = response.Message;
                return result;
            }

            return ResponseBuilder.Create(ClientCode.Success);
        }
        #endregion

        #region 通过手机号删除会员标签

        /// <summary>
        /// 通过手机号删除会员标签
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DelTag")]
        public async Task<APIResponse> DeleteMemberTag([FromBody] AddMemberTagParam param)
        {
            var result = new APIResponse();

            if (param == null)
                return ResponseBuilder.Create(ClientCode.ParamsError);

            if (string.IsNullOrEmpty(param.Mobile) || param.TagIDList == null || !param.TagIDList.Any())
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.DeleteMemberTagAsync(new ClientUser.Service.ContractModel.DeleteMemberTagRequest
            {
                MallID = basicInfo.MallID,
                MemberTagIDList = param.TagIDList,
                Mobile = param.Mobile,
                Remark = HttpUtility.UrlDecode(param.Desc, System.Text.Encoding.UTF8)
            });

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = (int)response.Code;
                result.Message = response.Message;
                return result;
            }

            return ResponseBuilder.Create(ClientCode.Success);
        }
        #endregion

        #region 通过微信OpenID获取用户信息

        /// <summary>
        /// 通过微信OpenID获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByWXOpenID/")]
        public async Task<APIResponse<GetUserByWXOpenIDModel>> GetUserByWXOpenID([FromBody]GetUserByWXOpenIDParam param)
        {
            var result = new APIResponse<GetUserByWXOpenIDModel>();
            if (string.IsNullOrWhiteSpace(param.WXOpenID))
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
            var ou = await userService.GetUser(BasicInfo.MallID,6,param.WXOpenID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取 OpenUserID
            var users = await oauthService.GetOpenUser(ou.UserID, BasicInfo.ProjectID, BasicInfo.DevID);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ou.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetUserByWXOpenIDModel>>(UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message));
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new GetUserByWXOpenIDModel();
            result.Data.OpenUserID = users != null ? users.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;

            return result;
        }

        #endregion

        #region 通过支付宝id获取用户信息

        /// <summary>
        /// 通过支付宝id获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByAliUserID/")]
        public async Task<APIResponse<GetUserByAliUserIDModel>> GetUserByAliUserID([FromBody]GetUserByAliUserIDParam param)
        {
            var result = new APIResponse<GetUserByAliUserIDModel>();
            if (string.IsNullOrWhiteSpace(param.AliUserID))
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
            var ou = await userService.GetUser(BasicInfo.MallID, 5, param.AliUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取 OpenUserID
            var users = await oauthService.GetOpenUser(ou.UserID, BasicInfo.ProjectID, BasicInfo.DevID);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ou.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetUserByAliUserIDModel>>(UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message));
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new GetUserByAliUserIDModel();
            result.Data.OpenUserID = users != null ? users.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";

            return result;
        }

        #endregion

    }
}
