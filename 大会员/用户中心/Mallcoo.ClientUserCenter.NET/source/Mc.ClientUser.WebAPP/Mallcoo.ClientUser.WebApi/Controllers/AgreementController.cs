using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 协议
    /// </summary>
    public class AgreementController : BaseApiController
    {
        #region 仓储

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementRepo groupUserAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static GroupUserAgreementConfirmationRepo groupUserAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfirmationRepo>();
            }
        }
        private static UserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfirmationRepo>();
            }
        }
        private static GroupCustomAgreementRepo groupCustomAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupCustomAgreementRepo>();
            }
        }
        private static CustomAgreementRepo customAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomAgreementRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAgreementConfigV2Response> GetUserAgreementConfig(GetUserAgreementConfigV2Request request)
        {
            GetUserAgreementConfigV2Response res = new GetUserAgreementConfigV2Response();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await UserAgreementBusiness.GetUserAgreementConfig(request);
            //res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAgreementConfigV2Async(request);
            return res;
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<CheckUserAgreementConfirmV2Response> CheckUserAgreementConfirm(CheckUserAgreementConfirmRequest request)
        {

            CheckUserAgreementConfirmV2Response res = new CheckUserAgreementConfirmV2Response();
            res.Data = new CheckUserAgreementConfirmV2Model();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (UID <= 0)
            {
                return res;
            }

            request.UserID = UID;
            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null || !userAgreementConfig.IsOpenUserAgreement)
            {
                return res;
            }


            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (mall == null || !mall.GroupID.HasValue)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                    return res;
                }
                var groupUserAgreement = await UserAgreementBusiness.GetGroupUserAgreement(mall.GroupID.Value);//groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.Status == Mc.Mall.Enum.Status.Normal);
                if (groupUserAgreement == null || !groupUserAgreement.IsForcedConfirmation)
                {
                    return res;
                }

                if (groupUserAgreement.AgreementShowType != 0)
                {
                    groupUserAgreement.AgreementContent = "";
                    groupUserAgreement.PrivacyAgreementContent = "";
                }

                var userAC1 = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    if (userAC1 != null)
                    {
                        return res;
                    }

                    res.Data.IsNeedConfirmation = true;
                    res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementV2Model>(groupUserAgreement);
                    return res;
                }

                if ((userAC1 != null && userAC1.IsConfirmationCustomAgreement))
                {
                    return res;
                }

                var groupCustomAgreementList = await UserAgreementBusiness.GetGroupCustomerAgreement(groupUserAgreement.ID);//groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    return res;
                }

                res.Data.IsNeedConfirmation = true;
                res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementV2Model>(groupUserAgreement);
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<CustomAgreementModel>>(groupCustomAgreementList);

                return res;
            }
            var userAgreement = await UserAgreementBusiness.GetUserAgreement(request.MallID); //await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
            if (userAgreement == null || !userAgreement.IsForcedConfirmation)
            {
                return res;
            }

            if (userAgreement.AgreementShowType != 0)
            {
                userAgreement.AgreementContent = "";
                userAgreement.PrivacyAgreementContent = "";
            }

            var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);

            if (userAgreement.AgreementShowType != 2)
            {
                if (userAC != null)
                {
                    return res;
                }
                res.Data.IsNeedConfirmation = true;
                res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementV2Model>(userAgreement);
                return res;
            }

            if ((userAC != null && userAC.IsConfirmationCustomAgreement))
            {
                return res;
            }

            var customAgreementList = await UserAgreementBusiness.GetCustomerAgreement(userAgreement.ID);//await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
            if (customAgreementList == null || customAgreementList.Count == 0)
            {
                return res;
            }

            res.Data.IsNeedConfirmation = true;
            res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementV2Model>(userAgreement);
            res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<CustomAgreementModel>>(customAgreementList);
            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> UserAgreementConfirm(UserAgreementConfirmV2Request request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserID = UID;
            request.IsConfirmationCustomAgreement = true;
            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserAgreementConfirmV2Async(request);
            return res;
        }

        /// <summary>
        /// 获取用户隐私协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPrivacyAgreementResponse> GetPrivacyAgreement(GetPrivacyAgreementRequest request)
        {
            GetPrivacyAgreementResponse res = new GetPrivacyAgreementResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetPrivacyAgreementAsync(request);
            return res;
        }

        /// <summary>
        /// 用户隐私协议授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<ResponseModel> PrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            request.UserID = UID;

            if (request == null
                || request.UserAgreementID == 0
                || request.MallID == 0
                || (request.UserID == 0 && string.IsNullOrEmpty(request.LightUserID))
                || (request.Type != 1 && request.Type != 2)
                || !System.Enum.IsDefined(typeof(Mc.Mall.Enum.DataSource), request.DataSource))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PrivacyAgreementAuthAsync(request);
            return res;
        }

        /// <summary>
        /// 隐私协议撤回（一次性撤回所有协议，撤回成功后自动退登）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> PrivacyAgreementRevoke(PrivacyAgreementRevokeRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserID = UID;
            if (request.UserID == 0)
            {
                res.Code = CodeEnum.UserTokenError.GetValue();
                res.Message = CodeEnum.UserTokenError.GetDesc();
                return res;
            }

            // 1. 撤回隐私协议授权
            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PrivacyAgreementRevokeAsync(request);

            // 2. 退登：revoke 成功后联动退登，退登失败 best-effort，不回滚撤回
            try
            {
                var loginOutRequest = new LoginOutRequest
                {
                    UserID = UID,
                    MallID = request.MallID
                };
                await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(loginOutRequest);
            }
            catch (Exception ex)
            {
                // 隐私协议撤回后退登失败，best-effort 不回滚撤回
                res.Message = $"{res.Message}|退登失败:{ex.Message}";
            }

            return res;
        }

        /// <summary>
        /// 查询用户是否已授权当前商场的隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<CheckUserPrivacyAuthResponse> CheckUserPrivacyAuth(CheckUserPrivacyAuthRequest request)
        {
            CheckUserPrivacyAuthResponse res = new CheckUserPrivacyAuthResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            // 已登录用户用 UID 查询；游客用 LightUserID 查询
            request.UserID = UID;

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckUserPrivacyAuthAsync(request);
            return res;
        }

        #region 用户协议优化版
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetNewUserAgreementConfigResponse> GetNewUserAgreementConfig(GetNewUserAgreementConfigRequest request)
        {
            GetNewUserAgreementConfigResponse res = new GetNewUserAgreementConfigResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await NewUserAgreementBusiness.GetUserAgreementConfig(request);
            // res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewUserAgreementConfigAsync(request);
            return res;
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<NewCheckUserAgreementConfirmResponse> NewCheckUserAgreementConfirm(NewCheckUserAgreementConfirmRequest request)
        {
            NewCheckUserAgreementConfirmResponse res = new NewCheckUserAgreementConfirmResponse();
            res.Data = new CheckUserAgreementConfirmNewModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (UID <= 0)
            {
                return res;
            }

            request.UserID = UID;
            //res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.NewCheckUserAgreementConfirmAsync(request);
            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null)
            {
                return res;
            }

            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (mall == null || !mall.GroupID.HasValue)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                    return res;
                }
                var groupUserAgreement = await NewUserAgreementBusiness.GetGroupUserAgreement(mall.GroupID.Value);
                if (groupUserAgreement == null || !groupUserAgreement.IsForcedConfirmation)
                {
                    return res;
                }

                res.Data.Type = 2;
                var userAC1 = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    if (userAC1 != null)
                    {
                        return res;
                    }

                    res.Data.IsNeedConfirmation = true;
                    res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementNewModel>(groupUserAgreement);
                    return res;
                }

                if ((userAC1 != null && userAC1.IsConfirmationCustomAgreement))
                {
                    return res;
                }

                var groupCustomAgreementList = await NewUserAgreementBusiness.GetGroupCustomerAgreement(groupUserAgreement.ID);
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    return res;
                }

                res.Data.IsNeedConfirmation = true;
                res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementNewModel>(groupUserAgreement);
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<CustomAgreementNewModel>>(groupCustomAgreementList);

                return res;
            }
            var userAgreement = await NewUserAgreementBusiness.GetUserAgreement(request.MallID);
            if (userAgreement == null || !userAgreement.IsForcedConfirmation)
            {
                return res;
            }

            var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);

            if (userAgreement.AgreementShowType != 2)
            {
                if (userAC != null)
                {
                    return res;
                }
                res.Data.IsNeedConfirmation = true;
                res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementNewModel>(userAgreement);
                return res;
            }

            if ((userAC != null && userAC.IsConfirmationCustomAgreement))
            {
                return res;
            }

            var customAgreementList = await NewUserAgreementBusiness.GetCustomerAgreement(userAgreement.ID);
            if (customAgreementList == null || customAgreementList.Count == 0)
            {
                return res;
            }

            res.Data.IsNeedConfirmation = true;
            res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementNewModel>(userAgreement);
            res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<CustomAgreementNewModel>>(customAgreementList);
            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> NewUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID <= 0
                || request.UserAgreementID <= 0
                || (request.Type != 1 && request.Type != 2))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserID = UID;
            request.IsConfirmationCustomAgreement = true;
            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.NewUserAgreementConfirmAsync(request);
            return res;
        }
        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAgreementContentResponse> GetUserAgreementContent(GetUserAgreementContentRequest request)
        {
            GetUserAgreementContentResponse res = new GetUserAgreementContentResponse();
            var agreementShowTypeList = new List<int>() { 0, 1, 2 };
            if (request == null
                || request.MallID <= 0
                || request.ID <= 0
                || !agreementShowTypeList.Contains(request.AgreementShowType))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await NewUserAgreementBusiness.GetUserAgreementContent(request);
            //res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAgreementContentAsync(request);
            return res;
        }

        /// <summary>
        /// 获取用户隐私协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetNewPrivacyAgreementResponse> GetNewPrivacyAgreement(GetNewPrivacyAgreementRequest request)
        {
            GetNewPrivacyAgreementResponse res = new GetNewPrivacyAgreementResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewPrivacyAgreementAsync(request);
            return res;
        }

        /// <summary>
        /// 获取用户隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPrivacyAgreementContentResponse> GetPrivacyAgreementContent(GetPrivacyAgreementContentRequest request)
        {
            GetPrivacyAgreementContentResponse res = new GetPrivacyAgreementContentResponse();
            var agreementShowTypeList = new List<int>() { 0, 1, 2 };
            if (request == null
                || request.MallID <= 0
                || request.ID <= 0
                || !agreementShowTypeList.Contains(request.AgreementShowType))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            res = await NewUserAgreementBusiness.GetPrivacyAgreementContent(request);
            //res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetPrivacyAgreementContentAsync(request);
            return res;
        }
        #endregion
    }
}
