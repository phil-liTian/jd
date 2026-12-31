using Mc.ClientUser.API.Business.Model;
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

                result = await _userServiceProxy.LoginByMobileAsync(request.MallID, request.Mobile);
                return result;
            }

            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, 0);//注册黑名单拦截

            // 否则进入创建用户并登录
            var spec = new UserBaseInfoCreateSpec
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                LightUID = request.LightUID,
                DataSource = request.DataSource,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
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

            result = await _userServiceProxy.LoginByMobileAsync(request.MallID, request.Mobile);
            return result;
        }
        
        #endregion
    }
}