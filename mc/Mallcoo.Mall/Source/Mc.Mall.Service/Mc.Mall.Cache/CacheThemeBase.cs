using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    /// <summary>
    /// 主题redis缓存
    /// </summary>
    public class CacheThemeBase : RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_Theme"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["Cache_Theme_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        /// <summary>
        /// 
        /// </summary>
        public CacheThemeBase() :
            base(connectionString, database, serializer)
        {
            //_cacheClient = new RedisCacheClient(connectionString);
        }
    }
}
