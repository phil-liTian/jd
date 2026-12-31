using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service
{
    public class RedisServiceClient
    {
        private RedisCacheService redisCacheService;

        #region RedisServiceClient instance
        private static Lazy<RedisServiceClient> _instance = new Lazy<RedisServiceClient>(() => new RedisServiceClient());

        public static RedisCacheService CacheInstance
        {
            get
            {
                return _instance.Value.redisCacheService;
            }
        }

        public static void Init()
        {

        }

        public RedisServiceClient()
        {
            redisCacheService = new RedisCacheService();
            redisCacheService.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        #endregion
    }

    public class RedisCacheService : RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_WuYue_BI"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public RedisCacheService() :
            base(connectionString, database)
        {
        }
    }
}
