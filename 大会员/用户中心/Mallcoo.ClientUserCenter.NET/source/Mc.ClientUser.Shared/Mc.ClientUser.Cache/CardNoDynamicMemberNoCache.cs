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
    /// 动态会员码与会员卡号Cache
    /// </summary>
    public class CardNoDynamicMemberNoCache
    {
        private CacheBase CacheBase;

        #region Instance

        private static Lazy<CardNoDynamicMemberNoCache> _instance = new Lazy<CardNoDynamicMemberNoCache>(() => new CardNoDynamicMemberNoCache());
        public static CardNoDynamicMemberNoCache Instance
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
        private CardNoDynamicMemberNoCache()
        {
            CacheBase = new CacheBase();
            CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }

        private static string CardNoDynamicMemberNoGetKey(string dynamicMemberNo)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.CardNoDynamicMemberNo, dynamicMemberNo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public bool Remove(string dynamicMemberNo)
        {
            return CacheBase.Remove(CardNoDynamicMemberNoGetKey(dynamicMemberNo));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public Task<bool> RemoveAsync(string dynamicMemberNo)
        {
            return CacheBase.RemoveAsync(CardNoDynamicMemberNoGetKey(dynamicMemberNo));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cardNo"></param>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(string dynamicMemberNo,string cardNo)
        {
            var ts = TimeSpan.FromSeconds(120);
            return CacheBase.SetAsync<string>(CardNoDynamicMemberNoGetKey(dynamicMemberNo), cardNo, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cardNo"></param>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public bool Set(string dynamicMemberNo, string cardNo)
        {
            var ts = TimeSpan.FromSeconds(120);
            return CacheBase.Set<string>(CardNoDynamicMemberNoGetKey(dynamicMemberNo), cardNo, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public async Task<string> GetAsync(string dynamicMemberNo)
        {
            return await CacheBase.GetAsync<string>(CardNoDynamicMemberNoGetKey(dynamicMemberNo));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicMemberNo"></param>
        /// <returns></returns>
        public string Get(string dynamicMemberNo)
        {
            return CacheBase.Get<string>(CardNoDynamicMemberNoGetKey(dynamicMemberNo));
        }
    }
}
