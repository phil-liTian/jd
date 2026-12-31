using Mc.Park.Entity;
using Microsoft.Extensions.Configuration;
using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Cache
{
    public class DiscountCacheBase: RedisCacheClient

    {
        private static readonly string connectionString = RepositoryContainer.Resolve<IConfiguration>()["UserTokenCache:ConnectionString"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = RepositoryContainer.Resolve<IConfiguration>()["UserTokenCache:Database"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        public DiscountCacheBase() :
            base(connectionString, database, serializer)
        {
        }
    }
}
