using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Serializer;

namespace Mc.Mall.Cache
{
    public class PromotionCacheBase : Raven.CacheClient.RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Promotion_Host"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["Redis_Promotion_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);

        /// <summary>
        /// 
        /// </summary>
        public PromotionCacheBase() :
            base(connectionString, database, serializer)
        {
            //_cacheClient = new RedisCacheClient(connectionString);
        }
    }
}
