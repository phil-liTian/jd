using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商场基础配置业务逻辑
    /// </summary>
    public class MallConfigBusiness
    {
        #region GetInstance

        private static Lazy<MallConfigBusiness> _instance = new Lazy<MallConfigBusiness>(() => new MallConfigBusiness());
        public static MallConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <returns></returns>
        public MallConfig GetByMallID(long mid)
        {
            return MallConfigRep.GetByMallID(mid);
        }

        /// <summary>
        /// 从缓存中获取MallConfig配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public MallConfig GetByCache(long mallID)
        {
            string cacheKey = string.Format("mallCsutomName_{0}", mallID);
            var cache = System.Runtime.Caching.MemoryCache.Default;
            MallConfig mallConfig = cache.Get(cacheKey) as MallConfig;
            if (mallConfig == null)
            {
                mallConfig = MallConfigRep.GetByMallID(mallID);
                if (mallConfig == null) { mallConfig = new MallConfig(); }
                cache.AddOrGetExisting(cacheKey, mallConfig, DateTimeOffset.UtcNow.AddMinutes(10));
            }

            return mallConfig;
        }
    }
}
