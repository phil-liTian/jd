using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Cache
{
    public class CacheBase : RedisCacheClient
    {
        //private RedisCacheClient _cacheClient;
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser"];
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
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        /// <summary>
        /// 
        /// </summary>
        public CacheBase() : 
            base(connectionString, database,serializer)
        {
            //_cacheClient = new RedisCacheClient(connectionString);
        }
    }
}
