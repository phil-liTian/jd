using Mc.PayCenter.Config;
using Mc.PayCenter.Util;
using Raven.CacheClient;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(CacheService))]
    public class CacheService
    {
         readonly RedisCacheClient Client;

        public CacheService()
        {
            Client=new RedisCacheClient(ConfigContainer.PayCenter_Redis,ConfigContainer.PayCenter_Redis_DB);
        }

        public long IncByKey(string key)
        {
           return Client.Database.StringIncrement(key);
        }
    }
}
