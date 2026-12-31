using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public static class AgreementV3Service
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static UserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfirmationRepo>();
            }
        }
        private static GroupUserAgreementConfigRepo groupUserAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfigRepo>();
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
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> agreementConfigOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, GetNewUserAgreementConfigModel> agreementConfigDict = new ConcurrentDictionary<long, GetNewUserAgreementConfigModel>();

        /// <summary>
        /// 用户协议缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updAgreementConfigDict(long mallID, GetNewUserAgreementConfigModel model)
        {
            if (agreementConfigOutTimeDict.ContainsKey(mallID))
            {
                agreementConfigOutTimeDict.TryRemove(mallID, out _);
            }

            if (agreementConfigDict.ContainsKey(mallID))
            {
                agreementConfigDict.TryRemove(mallID, out _);
            }

            agreementConfigOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(1));
            agreementConfigDict.TryAdd(mallID, model);
        }

        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetNewUserAgreementConfigResponse> GetNewUserAgreementConfig(GetNewUserAgreementConfigRequest request)
        {
            GetNewUserAgreementConfigResponse res = new GetNewUserAgreementConfigResponse();

            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (agreementConfigOutTimeDict.ContainsKey(request.MallID)
                && agreementConfigOutTimeDict[request.MallID] > DateTime.Now
                && agreementConfigDict.ContainsKey(request.MallID))
            {
                res.Data = agreementConfigDict[request.MallID];
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null)
            {
                updAgreementConfigDict(request.MallID, null);
                return res;
            }

            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                if (mall == null)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                    return res;
                }

                // 填充集团用户协议配置
                var groupUserAgreementConfig = await groupUserAgreementConfigRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
                if (groupUserAgreementConfig == null)
                {
                    updAgreementConfigDict(request.MallID, null);
                    return res;
                }

                res.Data = ModelConverter.ConvertObject<GroupUserAgreementConfig, GetNewUserAgreementConfigModel>(groupUserAgreementConfig);
                res.Data.Type = 2;
                res.Data.MallID = request.MallID;
                // 填充集团用户协议
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.IsForcedConfirmation, t.IsDefultChecked, t.PrivacyAgreementName });
                if (groupUserAgreement == null)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }

                res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementNewModel>(groupUserAgreement);
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }
                var groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.IsForcedConfirmation, t.IsDefultChecked, t.Weight });
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }

                groupCustomAgreementList = groupCustomAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<CustomAgreementNewModel>>(groupCustomAgreementList);
            }
            else
            {
                res.Data = ModelConverter.ConvertObject<UserAgreementConfig, GetNewUserAgreementConfigModel>(userAgreementConfig);
                var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.IsForcedConfirmation, t.IsDefultChecked, t.PrivacyAgreementName });
                if (userAgreement == null)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }

                res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementNewModel>(userAgreement);
                if (userAgreement.AgreementShowType != 2)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }
                var customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.IsForcedConfirmation, t.IsDefultChecked, t.Weight });
                if (customAgreementList == null || customAgreementList.Count == 0)
                {
                    updAgreementConfigDict(request.MallID, res.Data);
                    return res;
                }
                customAgreementList = customAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<CustomAgreementNewModel>>(customAgreementList);
            }

            updAgreementConfigDict(request.MallID, res.Data);
            return res;
        }

        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<NewCheckUserAgreementConfirmResponse> NewCheckUserAgreementConfirm(NewCheckUserAgreementConfirmRequest request)
        {
            NewCheckUserAgreementConfirmResponse res = new NewCheckUserAgreementConfirmResponse();
            res.Data = new CheckUserAgreementConfirmNewModel();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null)
            {
                return res;
            }

            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (mall == null)
                {
                    res.Code = CodeEnum.MallNotExist.GetValue();
                    res.Message = CodeEnum.MallNotExist.GetDesc();
                    return res;
                }
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.IsForcedConfirmation && t.Status == Mc.Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.IsForcedConfirmation, t.IsDefultChecked, t.PrivacyAgreementName });
                if (groupUserAgreement == null)
                {
                    return res;
                }

                var userAC1 = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    if (userAC1 != null)
                    {
                        return res;
                    }

                    res.Data.IsNeedConfirmation = true;
                    res.Data.Type = 2;
                    res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementNewModel>(groupUserAgreement);
                    return res;
                }

                if (userAC1 != null && userAC1.IsConfirmationCustomAgreement)
                {
                    return res;
                }

                var groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.IsForcedConfirmation, t.IsDefultChecked, t.Weight });
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    return res;
                }

                res.Data.IsNeedConfirmation = true;
                res.Data.Type = 2;
                res.Data.UserAgreement = ModelConverter.ConvertObject<GroupUserAgreement, UserAgreementNewModel>(groupUserAgreement);
                groupCustomAgreementList = groupCustomAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<CustomAgreementNewModel>>(groupCustomAgreementList);

                return res;
            }

            var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.IsForcedConfirmation && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.IsForcedConfirmation, t.IsDefultChecked, t.PrivacyAgreementName });
            if (userAgreement == null)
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

            if (userAC != null && userAC.IsConfirmationCustomAgreement)
            {
                return res;
            }

            var customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.IsForcedConfirmation, t.IsDefultChecked, t.Weight });
            if (customAgreementList == null || customAgreementList.Count == 0)
            {
                return res;
            }

            res.Data.IsNeedConfirmation = true;
            res.Data.UserAgreement = ModelConverter.ConvertObject<UserAgreement, UserAgreementNewModel>(userAgreement);
            customAgreementList = customAgreementList.OrderByDescending(t => t.Weight).ToList();
            res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<CustomAgreementNewModel>>(customAgreementList);
            return res;
        }

        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserAgreementContentResponse> GetUserAgreementContent(GetUserAgreementContentRequest request)
        {
            GetUserAgreementContentResponse res = new GetUserAgreementContentResponse();
            List<int> typeList = new List<int>() { 1, 2 };
            List<int> agreementShowTypeList = new List<int>() { 0, 1, 2 };
            if (request == null
                || request.MallID <= 0
                || request.ID <= 0
                || !typeList.Contains(request.Type)
                || !agreementShowTypeList.Contains(request.AgreementShowType))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            #region 获取商场协议内容
            if (request.Type == 1)
            {
                if (request.AgreementShowType == 2)
                {
                    var customAgreement = await customAgreementRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
                    if (customAgreement == null)
                    {
                        return res;
                    }

                    res.Data = new AgreementContentModel();
                    res.Data.AgreementContent = customAgreement.AgreementContent;
                    return res;
                }

                var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
                if (userAgreement == null)
                {
                    return res;
                }

                res.Data = new AgreementContentModel();
                if (request.AgreementShowType == 0)
                {
                    res.Data.AgreementContent = userAgreement.AgreementContent;
                    res.Data.PrivacyAgreementContent = userAgreement.PrivacyAgreementContent;
                }
                else
                {
                    res.Data.AgreementContent = userAgreement.AgreementDiyContent;
                }

                return res;
            }
            #endregion

            #region 获取集团协议内容
            if (request.AgreementShowType == 2)
            {
                var groupCustomAgreement = await groupCustomAgreementRepo.GetAsync(t => t.ID == request.ID && t.GroupID == mall.GroupID);
                if (groupCustomAgreement == null)
                {
                    return res;
                }

                res.Data = new AgreementContentModel();
                res.Data.AgreementContent = groupCustomAgreement.AgreementContent;
                return res;
            }

            var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.ID == request.ID && t.GroupID == mall.GroupID);
            if (groupUserAgreement == null)
            {
                return res;
            }

            res.Data = new AgreementContentModel();
            if (request.AgreementShowType == 0)
            {
                res.Data.AgreementContent = groupUserAgreement.AgreementContent;
                res.Data.PrivacyAgreementContent = groupUserAgreement.PrivacyAgreementContent;
            }
            else
            {
                res.Data.AgreementContent = groupUserAgreement.AgreementDiyContent;
            }
            #endregion

            return res;
        }

        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> NewUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.UserAgreementID == 0
                || request.MallID == 0
                || request.UserID == 0
                || (request.Type != 1 && request.Type != 2))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //开启集团用户协议
            if (request.Type == 2)
            {
                res = await GroupUserAgreementConfirm(request);
            }
            else
            {
                res = await MallUserAgreementConfirm(request);
            }

            return res;
        }

        /// <summary>
        /// 用户确认用户协议V2(集团)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> GroupUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();

            var mall = await mallrepo.GetAsync(t => t.ID == request.MallID);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.ID == request.UserAgreementID && t.GroupID == mall.GroupID);
            if (groupUserAgreement == null)
            {
                return res;
            }

            var groupUserAgreementConfirmation = new GroupUserAgreementConfirmation()
            {
                GroupID = mall.GroupID.Value,
                UserID = request.UserID,
                UserAgreementID = groupUserAgreement.ID,
                AgreementType = groupUserAgreement.AgreementShowType,
                MallID=request.MallID
            };

            //非自定义协议2.0配置
            if (groupUserAgreement.AgreementShowType != 2)
            {
                var groupUserAC1 = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (groupUserAC1 != null)
                {
                    return res;
                }

                await groupUserAgreementConfirmationRepo.InsertAsync(groupUserAgreementConfirmation);
                return res;
            }

            var groupUserAC = await groupUserAgreementConfirmationRepo.GetAsync(t => t.GroupID == mall.GroupID && t.UserID == request.UserID && t.UserAgreementID == groupUserAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (groupUserAC != null)
            {
                //用户可以反复确认，所以注释掉
                //if (groupUserAC.IsConfirmationCustomAgreement)
                //{
                //    return res;
                //}

                if (!request.IsConfirmationCustomAgreement)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                groupUserAgreementConfirmation.ID = groupUserAC.ID;
            }

            var groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.IsForcedConfirmation });
            if (groupCustomAgreementList?.Count > 0 && request.IsConfirmationCustomAgreement)
            {
                //用户确认的协议与当前配置不匹配
                if (request.CustomAgreementIDList?.Count > 0
                    && request.CustomAgreementIDList.Except(groupCustomAgreementList.Select(t => t.ID)).Count() > 0)
                {
                    res.Code = Code.AgreementCodeEnum.UserConfirmationAgreementNotEqualsConfig.GetValue();
                    res.Message = Code.AgreementCodeEnum.UserConfirmationAgreementNotEqualsConfig.GetDesc();
                    return res;
                }

                var forcedConfirmationList = groupCustomAgreementList.Where(t => t.IsForcedConfirmation).ToList();
                if (forcedConfirmationList?.Count > 0
                    && (request.CustomAgreementIDList == null || request.CustomAgreementIDList.Count == 0))
                {
                    res.Code = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetValue();
                    res.Message = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetDesc();
                    return res;
                }

                if (forcedConfirmationList?.Count > 0
                    && request.CustomAgreementIDList?.Count > 0
                    && forcedConfirmationList.Select(t => t.ID).Except(request.CustomAgreementIDList).Count() > 0)
                {
                    res.Code = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetValue();
                    res.Message = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetDesc();
                    return res;
                }

                groupUserAgreementConfirmation.CustomAgreementIDList = request.CustomAgreementIDList;
            }

            if (groupUserAgreementConfirmation.ID > 0)
            {
                await groupUserAgreementConfirmationRepo.UpdateOneAsync(t => t.ID == groupUserAgreementConfirmation.ID,
                    GroupUserAgreementConfirmationRepo.Update.Set(t => t.IsConfirmationCustomAgreement, true)
                    .Set(t => t.CustomAgreementIDList, groupUserAgreementConfirmation.CustomAgreementIDList)
                    .Set(t => t.MallID, request.MallID)
                    .Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                groupUserAgreementConfirmation.IsConfirmationCustomAgreement = request.IsConfirmationCustomAgreement;
                await groupUserAgreementConfirmationRepo.InsertAsync(groupUserAgreementConfirmation);
            }

            return res;
        }

        /// <summary>
        /// 用户确认用户协议V2(商场)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> MallUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            ResponseModel res = new ResponseModel();
            var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == request.UserAgreementID && t.MallID == request.MallID);
            if (userAgreement == null)
            {
                return res;
            }

            var userAgreementConfirmation = new UserAgreementConfirmation()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                UserAgreementID = userAgreement.ID,
                AgreementType = userAgreement.AgreementShowType
            };

            //非自定义协议2.0配置
            if (userAgreement.AgreementShowType != 2)
            {
                var userAC1 = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (userAC1 != null)
                {
                    return res;
                }

                await userAgreementConfirmationRepo.InsertAsync(userAgreementConfirmation);

                #region 用户协议确认事件订阅
                Mc.ClientUser.Business.UserBusniess.SendUserAgreementConfirmMQ(userAgreement.MallID, request.UserID, userAgreement.ID, userAgreement.AgreementVersionName, userAgreementConfirmation.CreateTime);
                #endregion

                return res;
            }

            var userAC = await userAgreementConfirmationRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.UserAgreementID == userAgreement.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userAC != null)
            {
                //用户可以反复确认，所以注释掉
                //if (userAC.IsConfirmationCustomAgreement)
                //{
                //    return res;
                //}

                if (!request.IsConfirmationCustomAgreement)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                userAgreementConfirmation.ID = userAC.ID;
            }

            var customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.IsForcedConfirmation });
            if (customAgreementList?.Count > 0 && request.IsConfirmationCustomAgreement)
            {
                if (request.CustomAgreementIDList?.Count > 0
                    && request.CustomAgreementIDList.Except(customAgreementList.Select(t => t.ID)).Count() > 0)
                {
                    res.Code = Code.AgreementCodeEnum.UserConfirmationAgreementNotEqualsConfig.GetValue();
                    res.Message = Code.AgreementCodeEnum.UserConfirmationAgreementNotEqualsConfig.GetDesc();
                    return res;
                }

                var forcedConfirmationList = customAgreementList.Where(t => t.IsForcedConfirmation).ToList();
                if (forcedConfirmationList?.Count > 0
                    && (request.CustomAgreementIDList == null || request.CustomAgreementIDList.Count == 0))
                {
                    res.Code = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetValue();
                    res.Message = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetDesc();
                    return res;
                }

                if (forcedConfirmationList?.Count > 0
                    && request.CustomAgreementIDList?.Count > 0
                    && forcedConfirmationList.Select(t => t.ID).Except(request.CustomAgreementIDList).Count() > 0)
                {
                    res.Code = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetValue();
                    res.Message = Code.AgreementCodeEnum.NeedForcedConfirmationAgreement.GetDesc();
                    return res;
                }

                userAgreementConfirmation.CustomAgreementIDList = request.CustomAgreementIDList;
            }

            if (userAgreementConfirmation.ID > 0)
            {
                await userAgreementConfirmationRepo.UpdateOneAsync(t => t.ID == userAgreementConfirmation.ID,
                    UserAgreementConfirmationRepo.Update.Set(t => t.IsConfirmationCustomAgreement, true)
                    .Set(t => t.CustomAgreementIDList, userAgreementConfirmation.CustomAgreementIDList)
                    .Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                userAgreementConfirmation.IsConfirmationCustomAgreement = request.IsConfirmationCustomAgreement;
                await userAgreementConfirmationRepo.InsertAsync(userAgreementConfirmation);

                #region 用户协议确认事件订阅
                Mc.ClientUser.Business.UserBusniess.SendUserAgreementConfirmMQ(userAgreement.MallID, request.UserID, userAgreement.ID, userAgreement.AgreementVersionName, userAgreementConfirmation.CreateTime);
                #endregion
            }

            return res;
        }
    }
}
