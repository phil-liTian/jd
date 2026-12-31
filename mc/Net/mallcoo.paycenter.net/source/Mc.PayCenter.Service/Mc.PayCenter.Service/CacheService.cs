using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Raven.CacheClient;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(ICacheService))]
    public class CacheService : ICacheService
    {
        readonly RedisCacheClient Client;

        public CacheService()
        {
            int db = int.Parse(GlobalConfigContainerUtil.Instance().Redis_PayCenter_DB);
            Client = new RedisCacheClient(GlobalConfigContainerUtil.Instance().Redis_PayCenter, db);
        }

        public long IncByKey(string key)
        {
            return Client.Database.StringIncrement(key);
        }

        /// <summary>
        /// 做一个简单的分布式锁
        /// </summary>
        /// <returns></returns>
        public ILockDistribute DistributedLock(string key, TimeSpan lockSpan)
        {
            return new DistributedLock(Client, key, lockSpan);
        }
    }


    public class DistributedLock : ILockDistribute
    {
        private RedisCacheClient Client;
        private string redisKey;
        private string token;
        private bool lockResult = false;
        public DistributedLock(RedisCacheClient client, string key, TimeSpan lockSpan)
        {
            Client = client;
            token = Guid.NewGuid().ToString();
            redisKey = key;
            lockResult = Client.Database.LockTake(redisKey, token, lockSpan);
        }

        public bool GetLockResult()
        {
            return lockResult;
        }

        public void Dispose()
        {
            Client.Database.LockRelease(redisKey, token);
        }
    }


}
