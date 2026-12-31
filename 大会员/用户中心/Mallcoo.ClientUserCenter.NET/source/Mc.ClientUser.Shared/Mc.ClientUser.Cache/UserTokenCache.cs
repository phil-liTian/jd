using Mc.CacheEntity;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    /// <summary>
    /// 
    /// </summary>
    public class UserTokenCache
    {
        private TokenCacheBase CacheBase;

        #region Instance

        private static Lazy<UserTokenCache> _instance = new Lazy<UserTokenCache>(() => new UserTokenCache());
        public static UserTokenCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private UserTokenCache()
        {
            CacheBase = new TokenCacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool Remove(string token)
        {
            return CacheBase.Remove(UserToken_CE.GetKey(token));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(string token)
        {
            return CacheBase.RemoveAsync(UserToken_CE.GetKey(token));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(UserToken_CE cacheEntity)
        {
            var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return CacheBase.SetAsync<UserToken_CE>(UserToken_CE.GetKey(cacheEntity.Token), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(UserToken_CE cacheEntity)
        {
            var ts = TimeSpan.FromSeconds(cacheEntity.Timeout);
            return CacheBase.Set<UserToken_CE>(UserToken_CE.GetKey(cacheEntity.Token), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<UserToken_CE> GetAsync(string token)
        {
            var res = await CacheBase.GetAsync<UserToken_CE>(UserToken_CE.GetKey(token));
            if (res != null)
            {
                res.Token = token;
            }
            return res;
            //return CacheBase.GetAsync<UserToken_CE>(UserToken_CE.GetKey(token)).ContinueWith(x => 
            //{
            //    x.Result.Token = token;
            //    return x.Result;
            //});
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public UserToken_CE Get(string token)
        {
            var res = CacheBase.Get<UserToken_CE>(UserToken_CE.GetKey(token));
            if (res != null)
            {
                res.Token = token;
            }
            return res;
        }
    }
}
