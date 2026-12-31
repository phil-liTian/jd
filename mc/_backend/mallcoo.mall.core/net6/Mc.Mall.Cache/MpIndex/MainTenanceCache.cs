using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache.MpIndex
{
    /// <summary>
    /// 维保数据缓存
    /// </summary>
    public class MainTenanceCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(4);

        #region Instance
        private static Lazy<MainTenanceCache> _instance = new Lazy<MainTenanceCache>(() => new MainTenanceCache());
        public static MainTenanceCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// IndexSummaryCache
        /// </summary>
        private MainTenanceCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 添加缓存
        /// </summary>
        public async Task<bool> SetAsync(string key, object value)
        {
            return await CacheBase.SetAsync(key, value,ts);
        }


        /// <summary>
        /// 添加缓存
        /// </summary>
        public bool Set(string key, object value)
        {
            return CacheBase.Set(key, value, ts);
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        public async Task<long> GetAsync(string key)
        {
            var res = await CacheBase.GetAsync<long>(key);
            return res;
        }


        /// <summary>
        /// 获取缓存
        /// </summary>
        public long Get(string key)
        {
            var res =  CacheBase.Get<long>(key);
            return res;
        }

        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public bool Remove(string key)
        {
            var res = CacheBase.Remove(key);
            return res;
        }

    }
}
