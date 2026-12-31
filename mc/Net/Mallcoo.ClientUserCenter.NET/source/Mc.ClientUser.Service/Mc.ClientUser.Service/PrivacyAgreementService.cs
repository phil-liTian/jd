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
    public static class PrivacyAgreementService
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

        private static PrivacyAgreementAuthHistoryRepo privacyAgreementAuthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PrivacyAgreementAuthHistoryRepo>();
            }
        }

        private static GroupPrivacyAgreementAuthHistoryRepo groupPrivacyAgreementAuthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupPrivacyAgreementAuthHistoryRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 用户隐私协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> privacyAgreementOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户隐私协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, GetPrivacyAgreementModel> privacyAgreementDict = new ConcurrentDictionary<long, GetPrivacyAgreementModel>();

        /// <summary>
        /// 用户隐私协议缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updPrivacyAgreementDict(long mallID, GetPrivacyAgreementModel model)
        {
            if (privacyAgreementOutTimeDict.ContainsKey(mallID))
            {
                privacyAgreementOutTimeDict.TryRemove(mallID, out _);
            }

            if (privacyAgreementDict.ContainsKey(mallID))
            {
                privacyAgreementDict.TryRemove(mallID, out _);
            }

            privacyAgreementOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(10));
            privacyAgreementDict.TryAdd(mallID, model);
        }

        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetPrivacyAgreementResponse> GetPrivacyAgreement(GetPrivacyAgreementRequest request)
        {
            GetPrivacyAgreementResponse res = new GetPrivacyAgreementResponse();

            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (privacyAgreementOutTimeDict.ContainsKey(request.MallID)
                && privacyAgreementOutTimeDict[request.MallID] > DateTime.Now
                && privacyAgreementDict.ContainsKey(request.MallID))
            {
                res.Data = privacyAgreementDict[request.MallID];
                return res;
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null)
            {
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
                    return res;
                }

                // 填充集团用户协议
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal);
                if (groupUserAgreement == null)
                {
                    return res;
                }

                res.Data = ModelConverter.ConvertObject<GroupUserAgreement, GetPrivacyAgreementModel>(groupUserAgreement);
                res.Data.MallID = request.MallID;
                res.Data.Type = 2;
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }

                var groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                groupCustomAgreementList = groupCustomAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<PrivacyCustomAgreementModel>>(groupCustomAgreementList);
            }
            else
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal);
                if (userAgreement == null)
                {
                    return res;
                }

                res.Data = ModelConverter.ConvertObject<UserAgreement, GetPrivacyAgreementModel>(userAgreement);
                res.Data.Type = 1;
                if (userAgreement.AgreementShowType != 2)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                var customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
                if (customAgreementList == null || customAgreementList.Count == 0)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                customAgreementList = customAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<PrivacyCustomAgreementModel>>(customAgreementList);
            }

            updPrivacyAgreementDict(request.MallID, res.Data);
            return res;
        }

        /// <summary>
        /// 隐私协议授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            ResponseModel res = new ResponseModel();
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

            if (request.Type == 2)
            {
                res = await GroupPrivacyAgreementAuth(request);
            }
            else
            {
                res = await MallPrivacyAgreementAuth(request);
            }

            return res;
        }
 
        /// <summary>
        /// 隐私协议授权(集团)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> GroupPrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            ResponseModel res = new ResponseModel();

            var mall = await mallrepo.GetAsync(t => t.ID == request.MallID);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.ID == request.UserAgreementID, includeFieldExp: x => new { x.ID, x.AgreementVersionName, x.GroupID });
            if (groupUserAgreement == null)
            {
                return res;
            }

            var privacyAgreementAuth = await groupPrivacyAgreementAuthHistoryRepo.GetAsync(t=>t.UserAgreementID==request.UserAgreementID
            &&t.UserID==request.UserID
            &&t.LightUserID==request.LightUserID
            && !t.IsRevoked);

            if (privacyAgreementAuth != null)
            {
                return res;
            }

             privacyAgreementAuth = new GroupPrivacyAgreementAuthHistory()
            {
                GroupID = groupUserAgreement.GroupID,
                UserID = request.UserID,
                LightUserID = request.LightUserID,
                UserAgreementID = groupUserAgreement.ID,
                AgreementVersionName = groupUserAgreement.AgreementVersionName,
                DataSource=request.DataSource
            };

            await groupPrivacyAgreementAuthHistoryRepo.InsertAsync(privacyAgreementAuth);

            return res;
        }

        /// <summary>
        /// 隐私协议授权(商场)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> MallPrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            ResponseModel res = new ResponseModel();

            var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == request.UserAgreementID, includeFieldExp: x => new { x.ID, x.AgreementVersionName, x.MallID });
            if (userAgreement == null)
            {
                return res;
            }

            var privacyAgreementAuth = await privacyAgreementAuthHistoryRepo.GetAsync(t => t.UserAgreementID == request.UserAgreementID
            && t.UserID == request.UserID
            && t.LightUserID == request.LightUserID
            && !t.IsRevoked);

            if (privacyAgreementAuth != null)
            {
                return res;
            }

            privacyAgreementAuth = new PrivacyAgreementAuthHistory()
            {
                MallID = userAgreement.MallID,
                UserID = request.UserID,
                LightUserID = request.LightUserID,
                UserAgreementID = userAgreement.ID,
                AgreementVersionName = userAgreement.AgreementVersionName,
                DataSource = request.DataSource
            };

            await privacyAgreementAuthHistoryRepo.InsertAsync(privacyAgreementAuth);

            return res;
        }

        /// <summary>
        /// 隐私协议撤回（一次性撤回所有协议，软删除授权记录）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PrivacyAgreementRevoke(PrivacyAgreementRevokeRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID == 0
                || (request.UserID == 0 && string.IsNullOrEmpty(request.LightUserID))
                || !System.Enum.IsDefined(typeof(Mc.Mall.Enum.DataSource), request.DataSource))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            // 不限 MallID/GroupID：一次性撤回该用户所有协议
            if (request.UserID > 0)
            {
                await privacyAgreementAuthHistoryRepo.UpdateManyAsync(
                    t => t.UserID == request.UserID && !t.IsRevoked,
                    PrivacyAgreementAuthHistoryRepo.Update
                        .Set(t => t.IsRevoked, true)
                        .Set(t => t.RevokeTime, DateTime.Now)
                        .Set(t => t.RevokeDataSource, request.DataSource));
                await groupPrivacyAgreementAuthHistoryRepo.UpdateManyAsync(
                    t => t.UserID == request.UserID && !t.IsRevoked,
                    GroupPrivacyAgreementAuthHistoryRepo.Update
                        .Set(t => t.IsRevoked, true)
                        .Set(t => t.RevokeTime, DateTime.Now)
                        .Set(t => t.RevokeDataSource, request.DataSource));
            }
            else if (!string.IsNullOrEmpty(request.LightUserID))
            {
                await privacyAgreementAuthHistoryRepo.UpdateManyAsync(
                    t => t.LightUserID == request.LightUserID && !t.IsRevoked,
                    PrivacyAgreementAuthHistoryRepo.Update
                        .Set(t => t.IsRevoked, true)
                        .Set(t => t.RevokeTime, DateTime.Now)
                        .Set(t => t.RevokeDataSource, request.DataSource));
                await groupPrivacyAgreementAuthHistoryRepo.UpdateManyAsync(
                    t => t.LightUserID == request.LightUserID && !t.IsRevoked,
                    GroupPrivacyAgreementAuthHistoryRepo.Update
                        .Set(t => t.IsRevoked, true)
                        .Set(t => t.RevokeTime, DateTime.Now)
                        .Set(t => t.RevokeDataSource, request.DataSource));
            }

            return res;
        }

        /// <summary>
        /// 查询用户是否已授权当前商场的隐私协议（未撤回才算已授权）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckUserPrivacyAuthResponse> CheckUserPrivacyAuth(CheckUserPrivacyAuthRequest request)
        {
            CheckUserPrivacyAuthResponse res = new CheckUserPrivacyAuthResponse();
            res.Data = new CheckUserPrivacyAuthModel();
            if (request == null
                || request.MallID == 0
                || (request.UserID == 0 && string.IsNullOrEmpty(request.LightUserID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            // 复用 GetPrivacyAgreement 的配置分支，定位当前商场生效的隐私协议
            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsOpenUserAgreement && t.Status == Mall.Enum.Status.Normal);
            if (userAgreementConfig == null)
            {
                // 未开启隐私协议，视为已授权，无需弹窗
                res.Data.IsAuthorized = true;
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
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, includeFieldExp: x => new { x.ID });
                if (groupUserAgreement == null)
                {
                    res.Data.IsAuthorized = true;
                    return res;
                }

                var authHistory = await groupPrivacyAgreementAuthHistoryRepo.GetAsync(t =>
                    t.UserAgreementID == groupUserAgreement.ID
                    && t.UserID == request.UserID
                    && t.LightUserID == request.LightUserID
                    && !t.IsRevoked);
                res.Data.IsAuthorized = authHistory != null;
                return res;
            }
            else
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, includeFieldExp: x => new { x.ID });
                if (userAgreement == null)
                {
                    res.Data.IsAuthorized = true;
                    return res;
                }

                var authHistory = await privacyAgreementAuthHistoryRepo.GetAsync(t =>
                    t.UserAgreementID == userAgreement.ID
                    && t.UserID == request.UserID
                    && t.LightUserID == request.LightUserID
                    && !t.IsRevoked);
                res.Data.IsAuthorized = authHistory != null;
                return res;
            }
        }
    }
}
