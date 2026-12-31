using Mc.CacheEntity;
using Raven.CacheClient;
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
    public class PageThemeCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 30);

        #region Instance

        private static Lazy<PageThemeCache> _instance = new Lazy<PageThemeCache>(() => new PageThemeCache());
        public static PageThemeCache Instance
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
        private PageThemeCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(PageTheme_CE cacheEntity)
        {
            return CacheBase.SetAsync<PageTheme_CE>(PageTheme_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(PageTheme_CE cacheEntity)
        {
            return CacheBase.Set<PageTheme_CE>(PageTheme_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<PageTheme_CE> GetAsync(long mallId)
        {
            var res = await CacheBase.GetAsync<PageTheme_CE>(PageTheme_CE.GetKey(mallId));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public PageTheme_CE Get(long mallId)
        {
            var res = CacheBase.Get<PageTheme_CE>(PageTheme_CE.GetKey(mallId));
            return res;
        }

    }

    /// <summary>
    /// 老的主题redis配置
    /// </summary>
    public class PageThemeOldCache
    {
        private CacheThemeBase CacheThemeBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 1);

        #region Instance

        private static Lazy<PageThemeOldCache> _instance = new Lazy<PageThemeOldCache>(() => new PageThemeOldCache());
        public static PageThemeOldCache Instance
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
        private PageThemeOldCache()
        {
            CacheThemeBase = new CacheThemeBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(PageTheme_CE cacheEntity)
        {
            return CacheThemeBase.SetAsync<PageTheme_CE>(PageTheme_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(PageTheme_CE cacheEntity)
        {
            return CacheThemeBase.Set<PageTheme_CE>(PageTheme_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }
    }
}
