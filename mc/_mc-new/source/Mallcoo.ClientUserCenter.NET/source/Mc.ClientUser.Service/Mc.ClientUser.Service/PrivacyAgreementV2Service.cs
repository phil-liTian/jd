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
    public static class PrivacyAgreementV2Service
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
        private static ConcurrentDictionary<long, GetNewPrivacyAgreementModel> privacyAgreementDict = new ConcurrentDictionary<long, GetNewPrivacyAgreementModel>();

        /// <summary>
        /// 用户隐私协议缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updPrivacyAgreementDict(long mallID, GetNewPrivacyAgreementModel model)
        {
            if (privacyAgreementOutTimeDict.ContainsKey(mallID))
            {
                privacyAgreementOutTimeDict.TryRemove(mallID, out _);
            }

            if (privacyAgreementDict.ContainsKey(mallID))
            {
                privacyAgreementDict.TryRemove(mallID, out _);
            }

            privacyAgreementOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(1));
            privacyAgreementDict.TryAdd(mallID, model);
        }

        /// <summary>
        /// 获取用户隐私协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetNewPrivacyAgreementResponse> GetNewPrivacyAgreement(GetNewPrivacyAgreementRequest request)
        {
            GetNewPrivacyAgreementResponse res = new GetNewPrivacyAgreementResponse();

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
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.PrivacyAgreementName, t.PrivacyTipsContent });
                if (groupUserAgreement == null)
                {
                    return res;
                }

                res.Data = ModelConverter.ConvertObject<GroupUserAgreement, GetNewPrivacyAgreementModel>(groupUserAgreement);
                res.Data.MallID = request.MallID;
                res.Data.Type = 2;
                if (groupUserAgreement.AgreementShowType != 2)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }

                var groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == groupUserAgreement.ID && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.Weight });
                if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                groupCustomAgreementList = groupCustomAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<GroupCustomAgreement>, List<PrivacyCustomAgreementNewModel>>(groupCustomAgreementList);
            }
            else
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == request.MallID && t.IsEnable && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.PrivacyAgreementName, t.PrivacyTipsContent });
                if (userAgreement == null)
                {
                    return res;
                }

                res.Data = ModelConverter.ConvertObject<UserAgreement, GetNewPrivacyAgreementModel>(userAgreement);
                res.Data.Type = 1;
                if (userAgreement.AgreementShowType != 2)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                var customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.IsPrivacy && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending, includeFieldExp: t => new { t.ID, t.MallID, t.AgreementName, t.AgreementVersionID, t.TipsCopywritingPrefix, t.IsAgreementContent, t.Weight });
                if (customAgreementList == null || customAgreementList.Count == 0)
                {
                    updPrivacyAgreementDict(request.MallID, res.Data);
                    return res;
                }
                customAgreementList = customAgreementList.OrderByDescending(t => t.Weight).ToList();
                res.Data.CustomUserAgreementList = ModelConverter.ConvertObject<List<CustomAgreement>, List<PrivacyCustomAgreementNewModel>>(customAgreementList);
            }

            updPrivacyAgreementDict(request.MallID, res.Data);
            return res;
        }

        /// <summary>
        /// 获取隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetPrivacyAgreementContentResponse> GetPrivacyAgreementContent(GetPrivacyAgreementContentRequest request)
        {
            GetPrivacyAgreementContentResponse res = new GetPrivacyAgreementContentResponse();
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
                    var customAgreement = await customAgreementRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID && t.IsPrivacy);
                    if (customAgreement == null)
                    {
                        return res;
                    }

                    res.Data = new PrivacyAgreementContentModel();
                    res.Data.AgreementContent = customAgreement.AgreementContent;
                    return res;
                }

                var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID && t.IsPrivacy, includeFieldExp: t => new { t.PrivacyAgreementContent, t.AgreementDiyContent });
                if (userAgreement == null)
                {
                    return res;
                }

                res.Data = new PrivacyAgreementContentModel();
                if (request.AgreementShowType == 0)
                {
                    res.Data.AgreementContent = userAgreement.PrivacyAgreementContent;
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
                var groupCustomAgreement = await groupCustomAgreementRepo.GetAsync(t => t.ID == request.ID && t.IsPrivacy && t.GroupID == mall.GroupID);
                if (groupCustomAgreement == null)
                {
                    return res;
                }

                res.Data = new PrivacyAgreementContentModel();
                res.Data.AgreementContent = groupCustomAgreement.AgreementContent;
                return res;
            }

            var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.ID == request.ID && t.GroupID == mall.GroupID && t.IsPrivacy, includeFieldExp: t => new { t.PrivacyAgreementContent, t.AgreementDiyContent });
            if (groupUserAgreement == null)
            {
                return res;
            }

            res.Data = new PrivacyAgreementContentModel();
            if (request.AgreementShowType == 0)
            {
                res.Data.AgreementContent = groupUserAgreement.PrivacyAgreementContent;
            }
            else
            {
                res.Data.AgreementContent = groupUserAgreement.AgreementDiyContent;
            }
            #endregion

            return res;
        }
    }
}
