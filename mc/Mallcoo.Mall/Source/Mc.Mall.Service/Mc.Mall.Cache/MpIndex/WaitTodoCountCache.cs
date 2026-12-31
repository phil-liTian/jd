using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache.MpIndex
{
    /// <summary>
    /// 
    /// </summary>
    public class WaitTodoCountCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromMinutes(5);

        #region Instance
        private static Dictionary<string, object> CacheDictionary = new Dictionary<string, object>();

        private static Lazy<WaitTodoCountCache> _instance = new Lazy<WaitTodoCountCache>(() => new WaitTodoCountCache());
        public static WaitTodoCountCache Instance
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
        private WaitTodoCountCache()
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

        public async Task<string> GetStringAsync(string key)
        {
            var res = await CacheBase.GetAsync<string>(key);
            return res;
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        public  long Get(string key)
        {
            var res =  CacheBase.Get<long>(key);
            return res;
        }

    }
}
