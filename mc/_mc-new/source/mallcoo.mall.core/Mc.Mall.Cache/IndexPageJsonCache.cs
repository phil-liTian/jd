using Mc.CacheEntity.Page;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using System;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    public class IndexPageJsonCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 30);

        #region Instance

        private static Lazy<IndexPageJsonCache> _instance = new Lazy<IndexPageJsonCache>(() => new IndexPageJsonCache());
        public static IndexPageJsonCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private IndexPageJsonCache()
        {
            CacheBase = new CacheBase();
        }

        public Task<bool> SetAsync(PageJson_CE cacheEntity)
        {
            return CacheBase.SetAsync<PageJson_CE>(PageJson_CE.GetKey(cacheEntity.MallID, cacheEntity.PlatForm, cacheEntity.PageType, cacheEntity.AppId), cacheEntity, ts);
        }

        public bool Set(PageJson_CE cacheEntity)
        {
            return CacheBase.Set<PageJson_CE>(PageJson_CE.GetKey(cacheEntity.MallID, cacheEntity.PlatForm, cacheEntity.PageType, cacheEntity.AppId), cacheEntity, ts);
        }

        public Task<PageJson_CE> GetAsync(long mallId, PlatForm platForm, PageType pageType,string appId="")
        {
            return CacheBase.GetAsync<PageJson_CE>(PageJson_CE.GetKey(mallId, platForm, pageType,appId));
        }

        public PageJson_CE Get(long mallId, PlatForm platForm, PageType pageType)
        {
            return CacheBase.Get<PageJson_CE>(PageJson_CE.GetKey(mallId, platForm, pageType));
        }

        public PageJson_CE GetHome(long mallId, PlatForm platForm, PageType pageType)
        {
            return CacheBase.Get<PageJson_CE>(PageJson_CE.GetKey(mallId, platForm, pageType));
        }

        public Task<PageJson_CE> GetAsync(string key)
        {
            return CacheBase.GetAsync<PageJson_CE>(key: key);
        }
        public Task<bool> SetAsync(PageJson_CE cacheEntity, string key)
        {
            return CacheBase.SetAsync<PageJson_CE>(key, cacheEntity, ts);
        }

        /// <summary>
        /// 获取侧边栏配置列表
        /// </summary>
        /// <param name="key">key</param>
        /// <returns></returns>
        public Task<string> GetMallListJson(string key)
        {
            return CacheBase.GetAsync<string>(key: key);
        }
        /// <summary>
        /// 设置缓存数据
        /// </summary>
        /// <param name="mallJson">商场Json</param>
        /// <param name="key">key</param>
        /// <returns></returns>
        public Task<bool> SetMallListJson(string mallJson, string key)
        {
            return CacheBase.SetAsync<string>(key, mallJson, ts);
        }
        /// <summary>
        /// 获取Key
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="platForm">平台</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="appId">小程序AppID</param>
        /// <returns></returns>
        public string GetMallJsonKey(long mallId, PlatForm platForm, PageType pageType, string appId = "")
        {
            return PageJson_CE.GetMallJsonKey(mallId, platForm, pageType, appId);
        }
        /// <summary>
        /// 获取全局配置Key
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="platForm">平台</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="appId">小程序AppID</param>
        /// <returns></returns>
        public string GetGlobalJsonKey(long mallId, PlatForm platForm, PageType pageType, string appId = "")
        {
            return PageJson_CE.GetGlobalJsonKey(mallId, platForm, pageType, appId);
        }
        /// <summary>
        /// 设置商场主题色缓存
        /// </summary>
        /// <param name="themeJson">商场主题色json配置</param>
        /// <param name="key">键</param>
        /// <param name="efectspan">有效时间</param>
        /// <returns></returns>
        public Task<bool> SetMallThemeJson(string themeJson, string key, TimeSpan efectspan)
        {
            return CacheBase.SetAsync<string>(key, themeJson, efectspan);
        }
        /// <summary>
        /// 通过主键获取商场主题色
        /// </summary>
        /// <param name="key">键</param>
        /// <returns></returns>
        public Task<string> GetThemeAsync(string key)
        {
            return CacheBase.GetAsync<string>(key: key);
        }

    }
}
