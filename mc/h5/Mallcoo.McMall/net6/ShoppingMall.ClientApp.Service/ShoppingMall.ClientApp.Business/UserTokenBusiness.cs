using Mallcoo.Lib.Entity;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util.Cache;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 用户身份令牌
    /// </summary>
    public class UserTokenBusiness
    {
        #region GetInstance

        private static Lazy<UserTokenBusiness> _instance = new Lazy<UserTokenBusiness>(() => new UserTokenBusiness());

        public static UserTokenBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private UserTokenBusiness()
        { }

        #region

        /// <summary>
        /// 用户Token
        /// </summary>
        UserTokenRepository UserTokenRep
        {
            get { return RepositoryContainer.Resolve<UserTokenRepository>(); }
        }

        /// <summary>
        /// 用户Token
        /// </summary>
        AppSettingRepository AppSettingRep
        {
            get { return RepositoryContainer.Resolve<AppSettingRepository>(); }
        }

        #endregion

        /// <summary>
        /// 验证用户Token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public Result<bool, long> Verify(string token, long mid)
        {
            var result = new Result<bool, long>();
            var cache = System.Runtime.Caching.MemoryCache.Default;
            string cacheKey = string.Format("{0}-{1}", token, mid);
            var item = cache.Get(cacheKey);
            if (item != null)
            {
                var uid= (long)item;
                result.Data = true;
                result.Data2 = uid;
            }
            else
            {
                var appSetting = AppSettingRep.GetByProjId(mid);
                if (appSetting == null)
                {
                    result.Code = CodeEnum.MallNotExist;
                    result.Message = "商场不存在";
                    return result;
                }
                var userToken = UserTokenRep.GetByToken(token, appSetting.ID);
                if (userToken == null || userToken.Token != token || userToken.UpdateTime.AddMonths(6) < userToken.UpdateTime)
                {
                    result.Code = CodeEnum.UserTokenIsError;
                    result.Message = "用户Token错误";
                    return result;
                }
                result.Data = true;
                result.Data2 = userToken.UID;
                cache.AddOrGetExistingWithTimeout(cacheKey, userToken.UID, 300);
            }
            return result;
        }
    }
}
