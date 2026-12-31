using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Configuration;

namespace Mc.ClientUser.Cache;

public class RiskCenterCacheBase : RedisCacheClient
{
    private static readonly string connectionString = ConfigurationManager.AppSettings["Cache_RiskCenter"];
    private static int database
    {
        get
        {
            int db = 0;
            var dbStr = ConfigurationManager.AppSettings["Cache_RiskCenter_DB"];
            if (!string.IsNullOrWhiteSpace(dbStr))
                db = int.Parse(dbStr);
            return db;
        }
    }
    private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);

    public RiskCenterCacheBase() : base(connectionString, database, serializer)
    {
    }
}
