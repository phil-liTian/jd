using Mc.Park.Entity;
using Microsoft.Extensions.Configuration;
using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Cache
{
    public class CacheBase : RedisCacheClient
    {

        private static readonly string connectionString = RepositoryContainer.Resolve<IConfiguration>()["ParkCache:ConnectionString"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = RepositoryContainer.Resolve<IConfiguration>()["ParkCache:Database"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);
     
        public CacheBase() :
            base(connectionString, database,serializer)
        {
        }
    }
}
