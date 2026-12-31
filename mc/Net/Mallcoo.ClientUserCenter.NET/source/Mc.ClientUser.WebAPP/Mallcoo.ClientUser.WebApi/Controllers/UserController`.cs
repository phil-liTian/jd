using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Common.Cache;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    partial class UserController
    {
        private readonly IUserServiceProxy _userServiceProxy = new UserServiceProxy(0);
        private readonly RiskDispositionService riskDispositionService = new RiskDispositionService();
        
        #region { 登录Token校验有效性（集团切换用） }

        /// <summary>
        /// 登录Token校验有效性（集团切换用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<EnvelopeResult<CheckTokenData>> CheckToken(Business.Model.CheckTokenRequest request)
        {
            var result = EnvelopeResult<CheckTokenData>.Empty();
            
            //判断是否为集团商场
            var commonCacheEnum = CommonCache.CommonCacheEnum.ProjectID;
            var projectConfigID = 0L;
            var projectMallIds = Enumerable.Empty<long>();

            var projectConfigIDString = await CommonCache.Instance.GetAsync(request.MallID, commonCacheEnum);
            if (projectConfigIDString.IsFalsy() || !long.TryParse(projectConfigIDString, out projectConfigID) || projectConfigID.IsFalsy())
            {
                var response = Mall.Client.APIClient.GetInstance.GetProjectConfig(new Mc.Mall.Service.ContractModel.GetProjectConfigRequest()
                {
                    MallID = request.MallID
                });
                if (response?.Code == 1 && response.Data != null)
                {
                    if (response.Data.MallIDList.Any())
                    {
                        projectMallIds = response.Data.MallIDList;
                    }

                    if (response.Data.ProjectConfigID > 0)
                    {
                        projectConfigID = response.Data.ProjectConfigID;
                        await CommonCache.Instance.SetAsync(request.MallID, commonCacheEnum, projectConfigID.ToString());
                    }
                }
            }

            if (projectConfigID.IsFalsy())
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = $"{CodeEnum.Fail.GetDesc()}: 项目类型错误";
                return result;
            }

            if (!projectMallIds.Any())
            {
                var projectMallIdsString = await CommonCache.Instance.GetAsync(projectConfigID, CommonCache.CommonCacheEnum.GetMidListByProjectConfig);
                if (projectMallIdsString.IsTruthy())
                {
                    projectMallIds = projectMallIdsString.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                        .Where(x => x.IsTruthy())
                        .Select(x => long.TryParse(x, out var mallID) ? mallID : 0)
                        .ToList();
                }
                else
                {
                    var response = Mall.Client.APIClient.GetInstance.GetProjectConfig(new Mc.Mall.Service.ContractModel.GetProjectConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (response?.Code == 1 && response.Data != null)
                    {
                        if (response.Data.MallIDList.Any())
                        {
                            projectMallIds = response.Data.MallIDList;
                            var mallIdsString = string.Join(",", projectMallIds);
                            await CommonCache.Instance.SetAsync(projectConfigID, CommonCache.CommonCacheEnum.GetMidListByProjectConfig, mallIdsString);
                        }
                    }
                }
            }

            result.Data.IsGroup = projectMallIds?.Count() > 0;
            result.Data.IsAvailableMall = result.Data.IsGroup
                                          && ProjectType == projectConfigID
                                          && Mc.Util.Version.IsSPMall(request.MallID) == Mc.Util.Version.IsSPProject(ProjectType ?? 0);

            result.Data.IsAvailableToken = result.Data.IsGroup && result.Data.IsAvailableMall;

            return result.WithOK();
        }

        #endregion

        #region { H5 版注册即登录（手机号+验证码）}

        [HttpPost]
        public async Task<UserLoginCModelResponse> RegisterIsLogin(UserRegisterIsLoginRequest request)
        {
            var result = new UserLoginCModelResponse();

            if (!request.IsValid())
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var checkCodeResponse = await _userServiceProxy.CheckCodeAsync(request.MallID, request.Mobile, request.VCode, request.SMSType);
            if (checkCodeResponse.IsNotSuccess())
            {
                result.Code = checkCodeResponse.Code;
                result.Message = checkCodeResponse.Message;
                return result;
            }
            
            // 查找手机号是否存在
            var userResult = await _userServiceProxy.GetUserByMobileAsync(request.MallID, request.Mobile);
            if (userResult.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
            {
                result.Code = userResult.Code;
                result.Message = userResult.Message;
                return result; // 如果用户已冻结，则直接返回，不创建用户
            }

            // 如果用户存在则登录
            if (userResult.IsSuccess())
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, 0);//登录黑名单拦截

                //风控中心验证（登录场景）
                int verifyType = 1;
                if (request.UseRiskControl)
                {
                    var riskParam = new RiskCheckParam();
                    riskParam.MallId = request.MallID;
                    riskParam.UserId = userResult.Data != null ? userResult.Data.ID.ToString() : "";
                    riskParam.Phone = request.Mobile;
                    riskParam.BusinessScene = "LOGIN_SMS_CODE";
                    var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
                    verifyType = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
                }

                result = await _userServiceProxy.LoginByMobileAsync(request.MallID, request.Mobile,ip:request.IP);
                if (request.UseRiskControl && verifyType == 1 && result.IsSuccess())
                {
                    await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
                }
                return result;
            }

            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, 0);//注册黑名单拦截

            //风控中心验证（注册场景）
            int verifyTypeRegister = 1;
            if (request.UseRiskControl)
            {
                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = "";
                riskParam.Phone = request.Mobile;
                riskParam.BusinessScene = "REGISTER";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
                verifyTypeRegister = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
            }

            // 否则进入创建用户并登录
            var spec = new UserBaseInfoCreateSpec
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                LightUID = request.LightUID,
                DataSource = request.DataSource,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                IP=request.IP
            };
            var postUserResult = await _userServiceProxy.CreateUserByBaseAsync(spec);
            if (postUserResult.IsNotSuccess())
            {
                result.Code = userResult.Code;
                result.Message = userResult.Message;
                return result;
            }

            // 2. 登录
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, 0);//登录黑名单拦截

            result = await _userServiceProxy.LoginByMobileAsync(request.MallID, request.Mobile,ip:request.IP);
            if (request.UseRiskControl && verifyTypeRegister == 1 && result.IsSuccess())
            {
                await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
            }
            return result;
        }

        /// <summary>
        /// H5 版注册即登录（风控版）
        /// </summary>
        [HttpPost]
        public async Task<UserLoginCModelResponse> RegisterIsLogin_Risk(UserRegisterIsLoginRequest request)
        {
            request.UseRiskControl = true;
            return await RegisterIsLogin(request);
        }
        
        #endregion
    }
}