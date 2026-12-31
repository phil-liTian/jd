using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Cache
{
    public class CacheUserCenterBase : RedisCacheClient
    {
        private static readonly string connectionString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserTokenCache:ConnectionString"];
        private static int database = 0;

        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        /// <summary>
        /// 
        /// </summary>
        public CacheUserCenterBase() :
            base(connectionString, database, serializer)
        {
        }
    }
}
