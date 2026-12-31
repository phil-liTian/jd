using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Common;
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
    #region 用户高级信息接口

    /// <summary>
    /// 用户高级信息接口
    /// </summary>
    [Route("User/AdvancedInfo/v1")]
    public class AdvancedInfoController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        #region 通过Token获取会员信息接口

        /// <summary>
        /// 通过Token获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByToken/")]
        public async Task<APIResponse<GetMemberByTokenModel>> GetMemberByToken([FromBody] GetMemberByTokenParam param)
        {
            var result = new APIResponse<GetMemberByTokenModel>();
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
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description() + "，用户数据不存在";
                result.Data = null;
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = checkResult.Data.UserID });

            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetMemberByTokenModel>>(UserTools.ResetMemberAPICode(resUser.Code, resUser.Message));
            }

            //重置会员异步开卡状态
            result = Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetMemberByTokenModel>>(UserTools.ResetAsyncCreateCardState((int)resUser.Data.SyncState, resUser.Data.SyncState.Description()));

            result.Data = new GetMemberByTokenModel();
            result.Data.OpenUserID = ou.OpenUserID;
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            result.Data.Expires = checkResult.Data.EndTime;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.SourceMallID = resUser.Data.SourceMallID;
            return result;
        }

        #endregion

        #region 通过会员卡号获取会员信息接口

        /// <summary>
        /// 通过会员卡号获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByMallCardNo/")]
        public async Task<APIResponse<GetMemberByCardNoModel>> GetMemberByMallCardNo([FromBody] GetMemberByCardNoParam param)
        {
            if (string.IsNullOrWhiteSpace(param.MallCardNo))
                return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 3, param.MallCardNo);
            if (user == null)
                return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);
            //if (ou == null)
            //    return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberByCardNoModel>(ClientCode.Success);
            result.Data = new GetMemberByCardNoModel();
            result.Data.OpenUserID = ou != null ? ou.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            //result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            //result.Data.Expires = checkResult.Data.EndTime;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.MallCardCode = resUser.Data.CardCode;
            result.Data.SourceMallID = resUser.Data.SourceMallID;

            return result;
        }

        #endregion

        #region 通过手机号获取会员信息接口

        /// <summary>
        /// 通过手机号获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByMobile/")]
        public async Task<APIResponse<GetMemberByMobileModel>> GetMemberByMobile([FromBody] GetMemberByMobileParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile))
                return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
            if (user == null)
                return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);
            //if (ou == null)
            //    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID, ISRealBonus = true });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.Success);
            result.Data = new GetMemberByMobileModel();
            result.Data.OpenUserID = ou != null ? ou.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            //result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            //result.Data.Expires = checkResult.Data.EndTime;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.MallCardCode = resUser.Data.CardCode;
            result.Data.SourceMallID = resUser.Data.SourceMallID;

            return result;
        }

        #endregion

        #region 通过OpenUserID获取会员信息接口

        /// <summary>
        /// 通过OpenUserID获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetGetMemberByOpenUserIDModel>> GetGetMemberByOpenUserID([FromBody] GetGetMemberByOpenUserIDParam param)
        {
            var result = new APIResponse<GetGetMemberByOpenUserIDModel>();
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
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description() + "，用户数据不存在";
                result.Data = null;
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ou.UserID });

            if (resUser.Code != 1 || resUser.Data == null)
            {
                return Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetGetMemberByOpenUserIDModel>>(UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message));
            }

            //重置会员异步开卡状态
            result = Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<GetGetMemberByOpenUserIDModel>>(UserTools.ResetAsyncCreateCardState((int)resUser.Data.SyncState, resUser.Data.SyncState.Description()));

            result.Data = new GetGetMemberByOpenUserIDModel();
            result.Data.OpenUserID = ou.OpenUserID;
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.SourceMallID = resUser.Data.SourceMallID;

            return result;
        }

        #endregion

        #region 根据会员ID更新会员状态

        /// <summary>
        /// 根据会员ID更新会员状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateStatus/ByThirdPartyCardID")]
        public async Task<APIResponse> UpdateStatusByThirdPartyCardID([FromBody] UpdateMemberStatusParam param)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(param.ThirdPartyCardID))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var changeStatusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeMallCardStatusAsync(new ClientUser.Service.ContractModel.ChangeMallCardStatusRequest
                {
                    MallID = basicInfo.MallID,
                    RefID = param.ThirdPartyCardID,
                    Status = param.MallCardStatus,
                });
                if (changeStatusRes.Code == 403)
                    return ResponseBuilder.Create(ClientCode.NotMember);
                if (changeStatusRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create(ClientCode.Fail);

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 会员信息变更
        /// <summary>
        /// 根据会员ID更新会员信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update/ByThirdPartyCardID")]
        public async Task<APIResponse> UpdateByThirdPartyCardID([FromBody] UpdateMemberInfoParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(param.ThirdPartyCardID))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                if (param.UpdateDic == null)
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                double bonus = 0;
                var dict = param.UpdateDic;
                var dict1 = new Dictionary<string, string>();
                foreach (var key in dict.Keys)
                {
                    if (key.Equals("VipGrade"))//第三方卡代码
                    {
                        if (string.IsNullOrWhiteSpace(dict["VipGrade"]))
                        {
                            return ResponseBuilder.Create(ClientCode.ParamsError);
                        }
                        else
                        {
                            dict1.Add("VipGrade", HttpUtility.UrlDecode(dict["VipGrade"], Encoding.UTF8));
                        }
                    }
                    if (key.Equals("Bonus"))
                    {
                        if (!double.TryParse(dict["Bonus"], out bonus))
                        {
                            return ResponseBuilder.Create(ClientCode.ParamsError);
                        }
                        else
                        {
                            dict1.Add("Bonus", dict["Bonus"]);
                        }
                    }
                    if (key.Equals("ThirdPartyCardID"))
                    {
                        if (string.IsNullOrWhiteSpace(dict["ThirdPartyCardID"]))
                        {
                            return ResponseBuilder.Create(ClientCode.ParamsError);
                        }
                        else
                        {
                            dict1.Add("RefID", dict["ThirdPartyCardID"]);
                        }
                    }
                    if (key.Equals("ThirdPartyCardNo"))
                    {
                        if (string.IsNullOrWhiteSpace(dict["ThirdPartyCardNo"]))
                        {
                            return ResponseBuilder.Create(ClientCode.ParamsError);
                        }
                        else
                        {
                            dict1.Add("CardNO", dict["ThirdPartyCardNo"]);
                        }
                    }
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest
                {
                    MallID = basicInfo.MallID,
                    RefID_get = param.ThirdPartyCardID,
                    UpdateDic = dict1
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 会员等级变更通知接口（线下CRM在发生了会员等级变更后，需要通过此接口通知MallCoo系统）

        /// <summary>
        /// 会员等级变更通知接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateGrade/Inform")]
        public async Task<APIResponse> UpdateGradeInform([FromBody] UpdateGradeInformParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(param.ThirdPartyCardID) || string.IsNullOrWhiteSpace(param.BeforeCardCode) || string.IsNullOrWhiteSpace(param.AfterCardCode))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }

                if (!(param.ChangeType == 0 || param.ChangeType == 1))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }

                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.MallCardUpGradeMQAsync(new MallCardUpGradeMQRequest
                {
                    MallID = basicInfo.MallID,
                    RefID_get = param.ThirdPartyCardID,
                    BeforeGradeID = HttpUtility.UrlDecode(param.BeforeCardCode, Encoding.UTF8),
                    AfterGradeID = HttpUtility.UrlDecode(param.AfterCardCode, Encoding.UTF8),
                    GradeType = (GradeType)param.ChangeType,
                    GradeChangeTime = param.ChangeTime,
                    Desc = HttpUtility.UrlDecode(param.Remark, Encoding.UTF8),
                    GradeChangeRuleID = param.GradeChangeRuleID,
                    GradeChangeType = param.GradeChangeType,
                    GradeChangeID = param.GradeChangeID,
                    TriggerMallID = param.TriggerMallID,
                    IsMessageSwitch = param.IsMessageSwitch,
                    SendTime = param.SendTime,
                    BusinessName = HttpUtility.UrlDecode(param.BusinessName),
                    BusinessParameter = HttpUtility.UrlDecode(param.BusinessParameter),
                    BusinessType = param.BusinessType,
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 会员等级变更
        /// <summary>
        /// 通过会员卡号或手机号变更会员等级
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateGrade/ByMobile")]
        public async Task<APIResponse> UpdateByMallCardNoOrMobile([FromBody] UpdateMemberGradeInfoParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(param.MallCardNo) && string.IsNullOrWhiteSpace(param.Mobile))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                if (string.IsNullOrWhiteSpace(param.CardCode) && param.MallCardTypeID <= 0)
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                var dict = new Dictionary<string, string>();
                if (!string.IsNullOrWhiteSpace(param.CardCode))
                {
                    dict.Add("VipGrade", HttpUtility.UrlDecode(param.CardCode, System.Text.Encoding.UTF8));
                }
                if (param.MallCardTypeID > 0)//同时传时以 MallCardTypeID 为主
                {
                    dict.Add("MemberCardConfigID", param.MallCardTypeID.ToString());
                }
                // 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
                dict.Add("BusinessType", "5");
                //业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
                dict.Add("BusinessName",  "开放平台");
                dict.Add("BusinessParameter", HttpUtility.UrlDecode(param.BusinessParameter));
                dict.Add("GraderecordRemark", HttpUtility.UrlDecode(param.Remark));                


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest
                {
                    MallID = basicInfo.MallID,
                    Mobile = param.Mobile,
                    CardNO_get = param.MallCardNo,
                    UpdateDic = dict,
                    Updator = basicInfo.AppID, //param.Updator,
                    UpdterID = 0,
                    Desc = HttpUtility.UrlDecode(param.Remark, System.Text.Encoding.UTF8)
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 开卡渠道判断

        /// <summary>
        /// 判断是否本应用引导开卡
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/IsDevTrans/")]
        public async Task<APIResponse<CheckIsDevTransModel>> CheckIsDevTrans([FromBody] CheckIsDevTransParam param)
        {
            if (string.IsNullOrWhiteSpace(param.MallCardNo) && string.IsNullOrWhiteSpace(param.Mobile))
                return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.BasicInfoIsNull);

            var user = new ClientUser.Service.ContractModel.UserBatchCModel();
            if (!string.IsNullOrWhiteSpace(param.MallCardNo))
            {
                user = await userService.GetUser(basicInfo.MallID, 3, param.MallCardNo);
            }
            else if (!string.IsNullOrWhiteSpace(param.Mobile))
            {
                user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
            }
            if (user == null)
                return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.Fail);
                }
            }
            if (resUser.Data.SyncState != ClientUser.Enum.SyncState.Success)
            {
                return ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.NotMember);
            }

            var result = ResponseBuilder.Create<CheckIsDevTransModel>(ClientCode.Success);
            result.Data = new CheckIsDevTransModel();
            result.Data.MembIsDevTrans = false;
            if (resUser.Data.BusinessSourceID == 1 && resUser.Data.BusinessSourceData != null && resUser.Data.BusinessSourceData.ToString() == basicInfo.AppID)
            {
                result.Data.MembIsDevTrans = true;
            }
            return result;
        }

        #endregion

        #region 通过微信OpenID获取会员信息接口

        /// <summary>
        /// 通过微信OpenID获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByWXOpenID/")]
        public async Task<APIResponse<GetMemberByWXOpenIDModel>> GetMemberByWXOpenID([FromBody] GetMemberByWXOpenIDParam param)
        {
            if (string.IsNullOrWhiteSpace(param.WXOpenID))
                return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 6, param.WXOpenID);
            if (user == null)
                return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);
            //if (ou == null)
            //    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberByWXOpenIDModel>(ClientCode.Success);
            result.Data = new GetMemberByWXOpenIDModel();
            result.Data.OpenUserID = ou != null ? ou.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            //result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            //result.Data.Expires = checkResult.Data.EndTime;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.SourceMallID = resUser.Data.SourceMallID;

            return result;
        }

        #endregion

        #region 通过支付宝ID获取会员信息接口

        /// <summary>
        /// 通过支付宝ID获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByAliUserID/")]
        public async Task<APIResponse<GetMemberByAliUserIDModel>> GetMemberByAliUserID([FromBody] GetMemberByAliUserIDParam param)
        {
            if (string.IsNullOrWhiteSpace(param.AliUserID))
                return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 5, param.AliUserID);
            if (user == null)
                return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberByAliUserIDModel>(ClientCode.Success);
            result.Data = new GetMemberByAliUserIDModel();
            result.Data.OpenUserID = ou != null ? ou.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            //result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            //result.Data.Expires = checkResult.Data.EndTime;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            result.Data.SourceMallID = resUser.Data.SourceMallID;

            return result;
        }

        #endregion

        #region 线下系统会员信息变更通知接口
        /// <summary>
        /// 线下系统会员信息变更通知接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update/Notice")]
        public async Task<APIResponse> UpdateNotice([FromBody] UpdateNoticeParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(param.ThirdPartyCardID) && string.IsNullOrWhiteSpace(param.Mobile))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.MemberNoticeAsync(new ClientUser.Service.ContractModel.MemberNoticeRquest
                {
                    MallID = basicInfo.MallID,
                    RefID = param.ThirdPartyCardID,
                    Mobile = param.Mobile
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 通过手机号获取用户资料接口

        /// <summary>
        /// 通过手机号获取用户资料接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetMemberInfo/ByMobile/")]
        public async Task<APIResponse<GetMemberInfoByMobileModel>> GetMemberInfoByMobile([FromBody] GetMemberInfoByMobileParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile))
                return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
            if (user == null)
                return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);
            //if (ou == null)
            //    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberInfoByMobileModel>(ClientCode.Success);
            result.Data = new GetMemberInfoByMobileModel();
            result.Data.OpenUserID = ou != null ? ou.OpenUserID : "";
            result.Data.NickName = resUser.Data.NickName;
            result.Data.Avatar = UserTools.GenerateAnExtranetAvatarAddress(resUser.Data.Avatar);
            result.Data.Mobile = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.InternationalMobileCode = CommonService.GetInternationalMobileCode(resUser.Data.Mobile);
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.MallCardNo = resUser.Data.CardNo;
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.ThirdPartyCardID = resUser.Data.ThirdCardID;
            result.Data.ThirdPartyCardNo = resUser.Data.CardNo;
            result.Data.Score = resUser.Data.Bonus;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Data.UserCreateTime = resUser.Data.UserCreateTime;
            result.Data.MallCardApplyTime = resUser.Data.MallCardApplyTime;
            //新增字段
            result.Data.IDNum = resUser.Data.IDNum;
            result.Data.Email = resUser.Data.Email;
            result.Data.Education = resUser.Data.Education;
            result.Data.Marital = resUser.Data.Marital;
            result.Data.HasChildren = resUser.Data.HasChildren;
            result.Data.ChildrenCount = resUser.Data.ChildrenCount;
            result.Data.ProvincialAreas = resUser.Data.ProvincialAreas;
            result.Data.Address = resUser.Data.Address;
            result.Data.Business = resUser.Data.Business;
            result.Data.Income = resUser.Data.Income;
            result.Data.Conveyance = resUser.Data.Conveyance;
            result.Data.Wechat = resUser.Data.Wechat;
            result.Data.Reference = resUser.Data.Reference;
            result.Data.HobbyList = resUser.Data.HobbyList;
            result.Data.ThirdCardNo = resUser.Data.ThirdCardNo;
            result.Data.IsPostal = resUser.Data.IsPostal;
            result.Data.FocusInfoList = resUser.Data.FocusInfoList;
            result.Data.AcceptInfoTypeList = resUser.Data.AcceptInfoTypeList;
            result.Data.ShoppingInterestList = resUser.Data.ShoppingInterestList;
            result.Data.ActiveInterestList = resUser.Data.ActiveInterestList;
            result.Data.CarNO = resUser.Data.CarNO;
            result.Data.InviteCode = resUser.Data.InviteCode;
            result.Data.Remark1 = resUser.Data.Remark1;
            result.Data.Remark2 = resUser.Data.Remark2;
            result.Data.Remark3 = resUser.Data.Remark3;
            result.Data.Remark4 = resUser.Data.Remark4;
            result.Data.Remark5 = resUser.Data.Remark5;
            result.Data.Remark6 = resUser.Data.Remark6;
            result.Data.Remark7 = resUser.Data.Remark7;
            result.Data.Remark8 = resUser.Data.Remark8;
            result.Data.Remark9 = resUser.Data.Remark9;
            result.Data.Remark10 = resUser.Data.Remark10;
            result.Data.Remark11 = resUser.Data.Remark11;
            result.Data.Remark12 = resUser.Data.Remark12;
            result.Data.Remark13 = resUser.Data.Remark13;
            result.Data.Remark14 = resUser.Data.Remark14;
            result.Data.Remark15 = resUser.Data.Remark15;
            result.Data.Remark16 = resUser.Data.Remark16;
            result.Data.Remark17 = resUser.Data.Remark17;
            result.Data.Remark18 = resUser.Data.Remark18;
            result.Data.Remark19 = resUser.Data.Remark19;
            result.Data.Remark20 = resUser.Data.Remark20;

            return result;
        }

        #endregion

        #region 根据手机号更新会员信息
        /// <summary>
        /// 根据手机号更新会员信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update/ByMobile")]
        public async Task<APIResponse> UpdateByMobile([FromBody] UpdateMemberInfoByMobileParam param)
        {
            var result = new APIResponse();


            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile))
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                if (string.IsNullOrWhiteSpace(param.UserInfo))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                param.UserInfo = HttpUtility.UrlDecode(param.UserInfo, Encoding.UTF8);
                string noFields = CommonService.GetNoneContainsField(param.UserInfo);
                if (!string.IsNullOrWhiteSpace(noFields))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "UserInfo不包含这些字段的定义：" + noFields);
                }

                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
                if (user == null)
                    return ResponseBuilder.Create(ClientCode.UserIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(new ClientUser.Service.ContractModel.UserPostRequestV2
                {
                    UserPostCModel = new UserPostCModel
                    {
                        MallID = basicInfo.MallID,
                        ID = user.UserID,
                    },
                    UserInfo = param.UserInfo,
                    ModifySource=3
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 根据第三方CRM关联ID/手机号 更新会员手机号
        /// <summary>
        /// 根据第三方CRM关联ID更新会员手机号
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeOnlineUserMobile")]
        public async Task<APIResponse> ChangeOnlineUserMobile([FromBody] ChangeOnlineUserMobileParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.OldMobile) || string.IsNullOrWhiteSpace(param.RefID))
                    return ResponseBuilder.Create(ClientCode.ParamsError);

                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeOnlineUserMobileAsync(new ClientUser.Service.ContractModel.ChangeOnlineUserMobileRequest() 
                {
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    OldMobile = param.OldMobile,
                    RefID = HttpUtility.UrlDecode(param.RefID),
                    Remark = HttpUtility.UrlDecode(param.Remark),
                    UpdatorID = param.UpdatorID,
                    Updator = HttpUtility.UrlDecode(param.Updator)
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
            return ResponseBuilder.Create(ClientCode.Error);
        }

        #endregion

        #region 会员注册
        /// <summary>
        /// 会员注册
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddMallCard")]
        public async Task<APIResponse> RegisterMember([FromBody] RegisterMemberParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.CardNo)
                    || string.IsNullOrWhiteSpace(param.CardTypeId) || string.IsNullOrWhiteSpace(param.CardTypeTitle))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMallCardMQAsync(new AddMallCardMQRequest
                {
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    CardNo = param.CardNo,
                    Code = param.CardTypeId,
                    CardTitle = HttpUtility.UrlDecode(param.CardTypeTitle),
                    CreateTime = param.CreateTime
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 修改用户资料
        /// <summary>
        /// 修改用户资料
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeUserInfo")]
        public async Task<APIResponse> UpdateUserInfo([FromBody] UpdateUserInfoParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeUserInfoMQAsync(new ChangeUserInfoMQRequet
                {
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    UserName = HttpUtility.UrlDecode(param.UserName),
                    Gender = param.Gender,
                    Age = param.Age,
                    Birthday = param.Birthday,
                    Email = param.Email,
                    Education = param.Education,
                    Marital = param.Marital,
                    HasChildren = param.HasChildren,
                    ProvincialAreas = HttpUtility.UrlDecode(param.ProvincialAreas),
                    Address = HttpUtility.UrlDecode(param.Address),
                    Business = HttpUtility.UrlDecode(param.Business),
                    Income = param.Income,
                    Conveyance = param.Conveyance,
                    Wechat = HttpUtility.UrlDecode(param.Wechat),
                    Reference = HttpUtility.UrlDecode(param.Reference),
                    InviteCode = HttpUtility.UrlDecode(param.InviteCode),
                    HobbyList = param.HobbyList,
                    ThirdCardNo = HttpUtility.UrlDecode(param.ThirdCardNo),
                    IsPostal = param.IsPostal,
                    CarNO = HttpUtility.UrlDecode(param.CarNO),
                    IDNum = param.IDNum,
                    CredentialsType = param.CredentialsType,
                    Credentials = HttpUtility.UrlDecode(param.Credentials),
                    ChildrenBirthday1 = param.ChildrenBirthday1,
                    ChildrenBirthday2 = param.ChildrenBirthday2,
                    ChildrenBirthday3 = param.ChildrenBirthday3,
                    ChildrenCount = param.ChildrenCount,
                    FocusInfoList = param.FocusInfoList,
                    AcceptInfoTypeList = param.AcceptInfoTypeList,
                    ShoppingInterestList = param.ShoppingInterestList,
                    ActiveInterestList = param.ActiveInterestList,
                    Remark1 = HttpUtility.UrlDecode(param.Remark1),
                    Remark2 = HttpUtility.UrlDecode(param.Remark2),
                    Remark3 = HttpUtility.UrlDecode(param.Remark3),
                    Remark4 = HttpUtility.UrlDecode(param.Remark4),
                    Remark5 = HttpUtility.UrlDecode(param.Remark5),
                    Remark6 = HttpUtility.UrlDecode(param.Remark6),
                    Remark7 = HttpUtility.UrlDecode(param.Remark7),
                    Remark8 = HttpUtility.UrlDecode(param.Remark8),
                    Remark9 = HttpUtility.UrlDecode(param.Remark9),
                    Remark10 = HttpUtility.UrlDecode(param.Remark10),
                    Remark11 = HttpUtility.UrlDecode(param.Remark11),
                    Remark12 = HttpUtility.UrlDecode(param.Remark12),
                    Remark13 = HttpUtility.UrlDecode(param.Remark13),
                    Remark14 = HttpUtility.UrlDecode(param.Remark14),
                    Remark15 = HttpUtility.UrlDecode(param.Remark15),
                    Remark16 = HttpUtility.UrlDecode(param.Remark16),
                    Remark17 = HttpUtility.UrlDecode(param.Remark17),
                    Remark18 = HttpUtility.UrlDecode(param.Remark18),
                    Remark19 = HttpUtility.UrlDecode(param.Remark19),
                    Remark20 = HttpUtility.UrlDecode(param.Remark20)
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 修改用户状态
        /// <summary>
        /// 修改用户状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeUserStatus")]
        public async Task<APIResponse> ChangeUserStatus([FromBody] ChangeUserStatusParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeUserStatusMQAsync(new ChangeUserStatusMQRequest
                {
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    Status = param.Status,
                    Updator = HttpUtility.UrlDecode(param.Updator),
                    UpdatorID = param.UpdatorID
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 修改会员状态
        /// <summary>
        /// 修改会员状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeMallCardStatus")]
        public async Task<APIResponse> ChangeMallCardStatus([FromBody] ChangeMallCardStatusParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo) || string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeMallCardStatusMQAsync(new ChangeMallCardStatusMQRequest
                {
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    CardNo = param.CardNo,
                    MallID = basicInfo.MallID,
                    Status = param.Status,
                    remark = HttpUtility.UrlDecode(param.Remark)
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 手机号变更
        [HttpPost]
        [Route("ChangeUserMobile")]
        public async Task<APIResponse> ChangeMobile([FromBody] ChangeOnlineUserMobileParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.OldMobile) || string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeUserMobileMQAsync(new ChangeUserMobileMQRequest
                {
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    OldMobile = param.OldMobile,
                    MallID = basicInfo.MallID,
                    Remark = HttpUtility.UrlDecode(param.Remark),
                    Updator = HttpUtility.UrlDecode(param.Updator),
                    UpdatorID = param.UpdatorID
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 修改用户风险类型（修改用户黑白名单）
        [HttpPost]
        [Route("ChangeUserRisk")]
        public async Task<APIResponse> ChangeUserRisk([FromBody] ChangeUserRiskParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserRiskMQAsync(new UserRiskMQRequest
                {
                    RefID = param.RefID,
                    Mobile = param.Mobile,
                    MallID = basicInfo.MallID,
                    RiskType = param.RiskType
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 会员保级事件
        [HttpPost]
        [Route("MallCardGradeRetain")]
        public async Task<APIResponse> MallCardGradeRetain([FromBody] MallCardGradeRetainParam param)
        {
            var result = new APIResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }


                //获取基础信息
                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                };

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.MallCardGradeRetainAsync(new MallCardGradeRetainRequest
                {
                    MallID = basicInfo.MallID,
                    RefID = param.RefID,
                    CurCardCode = param.CurCardCode,
                    CurCardTitle = HttpUtility.UrlDecode(param.CurCardTitle),
                    TargetCardCode = param.TargetCardCode,
                    TargetCardTitle = HttpUtility.UrlDecode(param.TargetCardTitle),
                    ExecutionTime = param.ExecutionTime,
                    Remark = HttpUtility.UrlDecode(param.Remark),
                    IsMessageSwitch = param.IsMessageSwitch,
                    SendTime = param.SendTime
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion
    }

    #endregion

}
