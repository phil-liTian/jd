using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Cache
{
    public class TradeCache
    {
        private static TradeCacheManager _instance;
        private static TradeCacheConfig config;
        private static object objLock = new object();

        /// <summary>
        /// 初始化数据
        /// </summary>
        public static void Init(TradeCacheConfig tradeCacheConfig)
        {
            config = tradeCacheConfig;
        }

        public static TradeCacheManager Instance()
        {
            //需要单例实现
            if (_instance == null)
            {
                lock (objLock)
                {
                    if (_instance == null)
                    {
                        _instance = new TradeCacheManager(config);
                    }
                }
            }
            return _instance;
        }
    }
}
