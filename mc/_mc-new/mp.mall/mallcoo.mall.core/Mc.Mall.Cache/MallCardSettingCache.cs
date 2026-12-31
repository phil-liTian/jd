using Mc.CacheEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    public class MallCardSettingCache
    {
        private CacheBase CacheBase;
        private static TimeSpan ts = TimeSpan.FromHours(24 * 30);

        #region Instance

        private static Lazy<MallCardSettingCache> _instance = new Lazy<MallCardSettingCache>(() => new MallCardSettingCache());
        public static MallCardSettingCache Instance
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
        private MallCardSettingCache()
        {
            CacheBase = new CacheBase();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public Task<bool> SetAsync(MallCardSetting_CE cacheEntity)
        {
            return CacheBase.SetAsync<MallCardSetting_CE>(MallCardSetting_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cacheEntity"></param>
        /// <returns></returns>
        public bool Set(MallCardSetting_CE cacheEntity)
        {
            return CacheBase.Set<MallCardSetting_CE>(MallCardSetting_CE.GetKey(cacheEntity.MallID), cacheEntity, ts);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<MallCardSetting_CE> GetAsync(long mallId)
        {
            var res = await CacheBase.GetAsync<MallCardSetting_CE>(MallCardSetting_CE.GetKey(mallId));
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public MallCardSetting_CE Get(long mallId)
        {
            var res = CacheBase.Get<MallCardSetting_CE>(MallCardSetting_CE.GetKey(mallId));
            return res;
        }

    }
}
