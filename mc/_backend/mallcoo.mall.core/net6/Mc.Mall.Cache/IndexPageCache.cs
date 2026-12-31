using Mc.CacheEntity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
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
    public class IndexPageCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 30);

        #region Instance

        private static Lazy<IndexPageCache> _instance = new Lazy<IndexPageCache>(() => new IndexPageCache());
        public static IndexPageCache Instance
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
        private IndexPageCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(IndexPageTotal_CE cacheEntity)
        {
            return CacheBase.SetAsync<IndexPageTotal_CE>(IndexPageTotal_CE.GetKey(cacheEntity.MallID, cacheEntity.PlatForm, cacheEntity.PageType,cacheEntity.AppId), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(IndexPageTotal_CE cacheEntity)
        {
            return CacheBase.Set<IndexPageTotal_CE>(IndexPageTotal_CE.GetKey(cacheEntity.MallID, cacheEntity.PlatForm, cacheEntity.PageType, cacheEntity.AppId), cacheEntity, ts);
        }

        public bool SetJsonHome(IndexPageTotal_CE cacheEntity)
        {
            return CacheBase.Set<IndexPageTotal_CE>(IndexPageTotal_CE.GetJsonKey(cacheEntity.MallID, cacheEntity.PlatForm, cacheEntity.PageType, cacheEntity.AppId), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<IndexPageTotal_CE> GetAsync(long mallId, PlatForm platForm = PlatForm.WeiXin, PageType pageType = PageType.IndexPage)
        {
            var res = await CacheBase.GetAsync<IndexPageTotal_CE>(IndexPageTotal_CE.GetKey(mallId, platForm, pageType));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public IndexPageTotal_CE Get(long mallId, PlatForm platForm = PlatForm.WeiXin, PageType pageType = PageType.IndexPage,string appId="")
        {
            var res = CacheBase.Get<IndexPageTotal_CE>(IndexPageTotal_CE.GetKey(mallId, platForm, pageType, appId));
            return res;
        }
        public IndexPageTotal_CE GetJsonHome(long mallId, PlatForm platForm = PlatForm.WeiXin, PageType pageType = PageType.IndexPage, string appId = "")
        {
            var res = CacheBase.Get<IndexPageTotal_CE>(IndexPageTotal_CE.GetJsonKey(mallId, platForm, pageType, appId));
            return res;
        }

        /// <summary>
        /// 删除缓存数据
        /// </summary>
        /// <param name="key">key</param>
        /// <returns></returns>
        public bool DelCache(string key)
        {
            try
            {
                var isDel= CacheBase.Remove(key);
                return isDel;
            }
            catch
            {
                return false;
            }
        }

    }
}
