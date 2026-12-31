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
    public class UserTicketCache
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<UserTicketCache> _instance = new Lazy<UserTicketCache>(() => new UserTicketCache());
        public static UserTicketCache Instance => _instance.Value;

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private UserTicketCache()
        {
            CacheBase = new CacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<long> GetAsync(string ticket, long mallId)
        {
            var cacheKey = $"cuser_token_ticket:{mallId}:{ticket}";
            var res = await CacheBase.GetAsync<UserToken_CE>(cacheKey);
            return res?.UID ?? 0L;
        }
    }
}
