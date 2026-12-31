using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.Business
{
    public class NewUserAgreementBusiness
    {
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static CustomAgreementRepo customAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomAgreementRepo>();
            }
        }
        private static GroupUserAgreementRepo groupUserAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static GroupCustomAgreementRepo groupCustomAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupCustomAgreementRepo>();
            }
        }
        #region 用户协议配置缓存
        /// <summary>
        /// 用户协议配置缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> userAgreementConfigOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, GetNewUserAgreementConfigModel> userAgreementConfigDict = new ConcurrentDictionary<long, GetNewUserAgreementConfigModel>();
        #endregion

        #region 用户协议内容
        /// <summary>
        /// 用户协议内容缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<string, DateTime> userAgreementContentOutTimeDict = new ConcurrentDictionary<string, DateTime>();
        /// <summary>
        /// 用户协议内容，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<string, AgreementContentModel> userAgreementContentDict = new ConcurrentDictionary<string, AgreementContentModel>();
        #endregion

        #region 用户隐私协议内容
        /// <summary>
        /// 用户隐私协议内容缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<string, DateTime> privacyAgreementContentOutTimeDict = new ConcurrentDictionary<string, DateTime>();
        /// <summary>
        /// 用户隐私协议内容，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<string, PrivacyAgreementContentModel> privacyAgreementContentDict = new ConcurrentDictionary<string, PrivacyAgreementContentModel>();
        #endregion

        #region 用户协议缓存
        /// <summary>
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> userAgreementOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, UserAgreement> userAgreementDict = new ConcurrentDictionary<long, UserAgreement>();


        /// <summary>
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> customerAgreementOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, List<CustomAgreement>> customerAgreementDict = new ConcurrentDictionary<long, List<CustomAgreement>>();
        #endregion

        #region 集团用户协议缓存
        /// <summary>
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> groupUserAgreementOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, GroupUserAgreement> groupUserAgreementDict = new ConcurrentDictionary<long, GroupUserAgreement>();


        /// <summary>
        /// 用户协议缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> groupCustomerAgreementOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 用户协议配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, List<GroupCustomAgreement>> groupCustomerAgreementDict = new ConcurrentDictionary<long, List<GroupCustomAgreement>>();
        #endregion

        public static async Task<UserAgreement> GetUserAgreement(long mallID)
        {
            UserAgreement userAgreement = null;
            DateTime outTime;
            if (userAgreementOutTimeDict.ContainsKey(mallID) && userAgreementOutTimeDict.TryGetValue(mallID, out outTime))
            {
                if (outTime >= DateTime.Now && userAgreementDict.ContainsKey(mallID) && userAgreementDict.TryGetValue(mallID, out userAgreement))
                {
                    return userAgreement;
                }
            }

            userAgreement = await userAgreementRepo.GetAsync(t => t.MallID == mallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal
            , includeFieldExp: t => new { t.ID, t.MallID, t.AgreementName, t.AgreementVersionName, t.AgreementShowType, t.AgreementDiyContent, t.IsForcedConfirmation, t.IsDefultChecked, t.PrivacyAgreementName });
            if (userAgreement == null)
            {
                return userAgreement;
            }

            userAgreementDict.TryRemove(mallID, out _);
            userAgreementDict.TryAdd(mallID, userAgreement);
            userAgreementOutTimeDict.TryRemove(mallID, out _);
            userAgreementOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(1));

            return userAgreement;
        }

        public static async Task<List<CustomAgreement>> GetCustomerAgreement(long agreementVersionID)
        {
            List<CustomAgreement> customAgreementList = null;
            DateTime outTime;
            if (customerAgreementOutTimeDict.ContainsKey(agreementVersionID) && customerAgreementOutTimeDict.TryGetValue(agreementVersionID, out outTime))
            {
                if (outTime >= DateTime.Now && customerAgreementDict.ContainsKey(agreementVersionID) && customerAgreementDict.TryGetValue(agreementVersionID, out customAgreementList))
                {
                    return customAgreementList;
                }
            }

            customAgreementList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == agreementVersionID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.Weight, sortType: SortType.Descending);
            if (customAgreementList == null || customAgreementList.Count == 0)
            {
                return customAgreementList;
            }

            customerAgreementDict.TryRemove(agreementVersionID, out _);
            customerAgreementDict.TryAdd(agreementVersionID, customAgreementList);
            customerAgreementOutTimeDict.TryRemove(agreementVersionID, out _);
            customerAgreementOutTimeDict.TryAdd(agreementVersionID, DateTime.Now.AddMinutes(1));

            return customAgreementList;
        }

        public static async Task<GroupUserAgreement> GetGroupUserAgreement(long groupID)
        {
            GroupUserAgreement groupUserAgreement = null;
            DateTime outTime;
            if (groupUserAgreementOutTimeDict.ContainsKey(groupID) && groupUserAgreementOutTimeDict.TryGetValue(groupID, out outTime))
            {
                if (outTime >= DateTime.Now && groupUserAgreementDict.ContainsKey(groupID) && groupUserAgreementDict.TryGetValue(groupID, out groupUserAgreement))
                {
                    return groupUserAgreement;
                }
            }

            groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == groupID && t.IsEnable && t.Status == Mall.Enum.Status.Normal
            ,includeFieldExp:t=>new {t.ID,t.GroupID,t.AgreementName,t.AgreementVersionName,t.AgreementShowType,t.AgreementDiyContent,t.IsForcedConfirmation,t.IsDefultChecked,t.PrivacyAgreementName });

            if (groupUserAgreement == null)
            {
                return groupUserAgreement;
            }

            groupUserAgreementDict.TryRemove(groupID, out _);
            groupUserAgreementDict.TryAdd(groupID, groupUserAgreement);
            groupUserAgreementOutTimeDict.TryRemove(groupID, out _);
            groupUserAgreementOutTimeDict.TryAdd(groupID, DateTime.Now.AddMinutes(1));

            return groupUserAgreement;
        }

        public static async Task<List<GroupCustomAgreement>> GetGroupCustomerAgreement(long agreementVersionID)
        {
            List<GroupCustomAgreement> groupCustomAgreementList = null;
            DateTime outTime;
            if (groupCustomerAgreementOutTimeDict.ContainsKey(agreementVersionID) && groupCustomerAgreementOutTimeDict.TryGetValue(agreementVersionID, out outTime))
            {
                if (outTime >= DateTime.Now && groupCustomerAgreementDict.ContainsKey(agreementVersionID) && groupCustomerAgreementDict.TryGetValue(agreementVersionID, out groupCustomAgreementList))
                {
                    return groupCustomAgreementList;
                }

            }

            groupCustomAgreementList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == agreementVersionID && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
            if (groupCustomAgreementList == null || groupCustomAgreementList.Count == 0)
            {
                return groupCustomAgreementList;
            }

            groupCustomerAgreementDict.TryRemove(agreementVersionID, out _);
            groupCustomerAgreementDict.TryAdd(agreementVersionID, groupCustomAgreementList);
            groupCustomerAgreementOutTimeDict.TryRemove(agreementVersionID, out _);
            groupCustomerAgreementOutTimeDict.TryAdd(agreementVersionID, DateTime.Now.AddMinutes(1));

            return groupCustomAgreementList;
        }

        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetNewUserAgreementConfigResponse> GetUserAgreementConfig(GetNewUserAgreementConfigRequest request)
        {
            GetNewUserAgreementConfigResponse res = new GetNewUserAgreementConfigResponse();
            var mallID = request.MallID;
            DateTime outTime;
            if (userAgreementConfigOutTimeDict.ContainsKey(mallID) && userAgreementConfigOutTimeDict.TryGetValue(mallID, out outTime))
            {
                GetNewUserAgreementConfigModel resData = null;
                if (outTime >= DateTime.Now && userAgreementConfigDict.ContainsKey(mallID) && userAgreementConfigDict.TryGetValue(mallID, out resData))
                {
                    res.Data = resData;
                    return res;
                }
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewUserAgreementConfigAsync(request);
            if (res.Code != 1)
            {
                return res;
            }

            userAgreementConfigDict.TryRemove(mallID, out _);
            userAgreementConfigDict.TryAdd(mallID, res.Data);
            userAgreementConfigOutTimeDict.TryRemove(mallID, out _);
            userAgreementConfigOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(1));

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
            var mallID = request.MallID;
            var keys = string.Format("{0}_{1}_{2}_{3}", request.MallID, request.ID, request.Type, request.AgreementShowType);
            DateTime outTime;
            if (userAgreementContentOutTimeDict.ContainsKey(keys) && userAgreementContentOutTimeDict.TryGetValue(keys, out outTime))
            {
                AgreementContentModel resData = null;
                if (outTime >= DateTime.Now && userAgreementContentDict.ContainsKey(keys) && userAgreementContentDict.TryGetValue(keys, out resData))
                {
                    res.Data = resData;
                    return res;
                }
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAgreementContentAsync(request);
            if (res.Code != 1)
            {
                return res;
            }

            userAgreementContentDict.TryRemove(keys, out _);
            userAgreementContentDict.TryAdd(keys, res.Data);
            userAgreementContentOutTimeDict.TryRemove(keys, out _);
            userAgreementContentOutTimeDict.TryAdd(keys, DateTime.Now.AddMinutes(10));

            return res;
        }

        /// <summary>
        /// 获取用户隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetPrivacyAgreementContentResponse> GetPrivacyAgreementContent(GetPrivacyAgreementContentRequest request)
        {
            GetPrivacyAgreementContentResponse res = new GetPrivacyAgreementContentResponse();
            var mallID = request.MallID;
            var keys = string.Format("{0}_{1}_{2}_{3}", request.MallID, request.ID, request.Type, request.AgreementShowType);
            DateTime outTime;
            if (privacyAgreementContentOutTimeDict.ContainsKey(keys) && privacyAgreementContentOutTimeDict.TryGetValue(keys, out outTime))
            {
                PrivacyAgreementContentModel resData = null;
                if (outTime >= DateTime.Now && privacyAgreementContentDict.ContainsKey(keys) && privacyAgreementContentDict.TryGetValue(keys, out resData))
                {
                    res.Data = resData;
                    return res;
                }
            }

            res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetPrivacyAgreementContentAsync(request);
            if (res.Code != 1)
            {
                return res;
            }

            privacyAgreementContentDict.TryRemove(keys, out _);
            privacyAgreementContentDict.TryAdd(keys, res.Data);
            privacyAgreementContentOutTimeDict.TryRemove(keys, out _);
            privacyAgreementContentOutTimeDict.TryAdd(keys, DateTime.Now.AddMinutes(10));

            return res;
        }
    }
}
