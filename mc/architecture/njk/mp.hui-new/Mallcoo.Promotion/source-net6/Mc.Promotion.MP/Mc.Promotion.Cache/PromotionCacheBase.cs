using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Cache
{
    public class PromotionCacheBase : Raven.CacheClient.RedisCacheClient
    {
        private static readonly string connectionString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Promotion_Host"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Redis_Promotion_DB"];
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
