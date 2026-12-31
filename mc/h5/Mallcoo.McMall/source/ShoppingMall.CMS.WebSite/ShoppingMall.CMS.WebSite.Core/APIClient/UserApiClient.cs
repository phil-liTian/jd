using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util.Cache;
using CMS.Auth.ServiceModel;
using Mc.ClientUser.Service.ContractModel;

namespace ShoppingMall.CMS.WebSite.Core.APIClient
{
    public class UserApiClient
    {
        #region GetInstance

        private static Lazy<UserApiClient> _instance = new Lazy<UserApiClient>(() => new UserApiClient());
        /// <summary>
        /// 获取实例
        /// </summary>
        public static UserApiClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private UserApiClient() { }

        #endregion

        #region 根据用户ID集合获取对应的用户信息集合
        /// <summary>
        /// 根据用户ID集合获取对应的用户信息集合
        /// </summary>
        /// <param name="userIDs">用户ID集合</param>
        /// <returns></returns>
        public static List<User> GetByIDs(long mallID, List<long> userIDs)
        {
            var getBatchUserRequest = new Mc.ClientUser.Service.ContractModel.GetUserBatchRequest()
            {
                GetList = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>()
            };
            foreach (var uid in userIDs)
            {
                getBatchUserRequest.GetList.Add(new Mc.ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = mallID, ParaType = 1, ParaValue = uid.ToString(), RefID = uid.ToString() });
            }
            var getBatchUserResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatch(getBatchUserRequest);
            if (getBatchUserResponse.Code != (int)CodeEnum.Success || getBatchUserResponse.Data == null || getBatchUserResponse.Data.UserBatchDic == null)
            {
                return null;
            }

            #region 拼接结果集
            List<User> data = new List<User>();
            foreach (var item in getBatchUserResponse.Data.UserBatchDic)
            {
                var user = item.Value;
                if (user == null)
                {   
                    user = new UserBatchCModel() { MallID = mallID, UserID = long.Parse(item.Key) };
                }
                data.Add(new User() { ID = user.UserID, Mobile = user.Mobile, NickName = user.NickName, Name = user.NickName });
            }
            #endregion

            return data;
        }
        #endregion

        /// <summary>
        /// 根据商场IDs,用户ID集合，批量获取用户信息集合
        /// </summary>
        /// <param name="mallIDs"></param>
        /// <param name="userIDs"></param>
        /// <returns></returns>
        public static List<User> GetByIDs(List<long> mallIDs, List<long> userIDs)
        {
            #region 获取用户列表

            var getBatchUserRequest = new Mc.ClientUser.Service.ContractModel.GetBatchUserRequest()
            {
                MallIDList = mallIDs,
                UserIDList = userIDs
            };
            var getBatchUserResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBatchUser(getBatchUserRequest);
            if (getBatchUserResponse.Code != (int)CodeEnum.Success || getBatchUserResponse.Data == null )
            {
                return null;
            }

            #endregion

            #region 获取用户基本信息 - 昵称，名称
            
            var GetBatchUserInfoRequest = new Mc.ClientUser.Service.ContractModel.GetBatchUserInfoRequest()
            {
                UserIDList = userIDs
            };
            var getBatchUserInfoResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBatchUserInfo(GetBatchUserInfoRequest);
            if (getBatchUserInfoResponse.Code != (int)CodeEnum.Success || getBatchUserInfoResponse.Data == null)
            {
                return null;
            }
            
            var userInfosDic = getBatchUserInfoResponse.Data.ToDictionary(x => x.UID);
            
            #endregion

            #region 拼接结果集
            List<User> data = new List<User>();

            getBatchUserResponse.Data.ForEach(A =>
            {
                data.Add(new User() { ID = A.ID, Mobile = A.Mobile, NickName = userInfosDic[A.ID].UserName, Name = userInfosDic[A.ID].UserName });
            });
            #endregion

            return data;
        }

        ///// <summary>
        ///// 获取商户信息
        ///// </summary>
        ///// <param name="shopID"></param>
        ///// <returns></returns>
        //public static List<User> GetByIDs(List<long> userIDs)
        //{
        //    var cache = System.Runtime.Caching.MemoryCache.Default;
        //    List<long> notExistIDs = new List<long>();
        //    List<User> users = new List<User>();
        //    foreach (var userID in userIDs)
        //    {
        //        var cacheKey = string.Format("userID-{0}", userID);
        //        var user = cache.Get(cacheKey) as User;
        //        if (user == null)
        //        {
        //            notExistIDs.Add(userID);
        //        }
        //        else
        //        {
        //            users.Add(user);
        //        }
        //    }
        //    if (notExistIDs.Count > 0)
        //    {
        //        var model = new UserSearchModel();
        //        model.UserIDs = notExistIDs;
        //        var result = CMSAPIClient._client.Post<UserSearchModel, Result<List<User>>>(CMSAPIUrlConfig.User_Search, model);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            if (result.Data != null && result.Data.Count > 0)
        //            {
        //                foreach (var user in result.Data)
        //                {
        //                    var cacheKey = string.Format("userID-{0}", user.ID);
        //                    cache.AddOrGetExisting(cacheKey, user);
        //                }
        //                users.AddRange(result.Data);
        //            }
        //        }
        //    }
        //    return users;
        //}
    }
}
