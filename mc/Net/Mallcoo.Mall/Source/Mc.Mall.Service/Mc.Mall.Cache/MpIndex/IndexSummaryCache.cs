using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    /// <summary>
    /// 
    /// </summary>
    public class IndexSummaryCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(12);

        #region Instance

        private static Lazy<IndexSummaryCache> _instance = new Lazy<IndexSummaryCache>(() => new IndexSummaryCache());
        public static IndexSummaryCache Instance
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
        private IndexSummaryCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(IndexSummary_CE cacheEntity)
        {
            return CacheBase.SetAsync<IndexSummary_CE>(IndexSummary_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(IndexSummary_CE cacheEntity)
        {
            return CacheBase.Set<IndexSummary_CE>(IndexSummary_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<IndexSummary_CE> GetAsync(long mallId)
        {
            var res = await CacheBase.GetAsync<IndexSummary_CE>(IndexSummary_CE.GetKey(mallId));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public IndexSummary_CE Get(long mallId)
        {
            var res = CacheBase.Get<IndexSummary_CE>(IndexSummary_CE.GetKey(mallId));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public  bool Remove(long mallId)
        {
            var res =  CacheBase.Remove(IndexSummary_CE.GetKey(mallId));
            return res;
        }
    }
}
