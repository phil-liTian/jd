using Raven.CacheClient;
using System;

namespace Mc.Settlement.Cache
{
    public class UniqueIndexCache
    {
        private RedisCacheClient _redisCacheClient;
        public UniqueIndexCache(RedisCacheClient redisCacheClient)
        {
            _redisCacheClient = redisCacheClient;
        }
        public bool LockTake(int bus, string key)
        {
            string cache_Key = "UniqueIndexCacche:";
            switch (bus)
            {
                case 1:
                    cache_Key += "BusinessUseDetail:";
                    break;
                case 2:
                    cache_Key += "businessCashDetail:";
                    break;
            }
            cache_Key += key;

            TimeSpan expiry = new TimeSpan(0, 0, 2);
            var lockstate = _redisCacheClient.Database.LockTake(key, "lock", expiry);
            if (!lockstate)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 添加Redis锁
        /// </summary>
        /// <param name="key"></param>
        /// <param name="lockSecond"></param>
        /// <returns></returns>
        public bool RedisLockTake(string key,int lockSecond)
        {
            TimeSpan expiry = new TimeSpan(0, 0, lockSecond);
            var lockstate = _redisCacheClient.Database.LockTake(key, "lock", expiry);
            if (!lockstate)
            {
                return true;
            }
            return false;
        }
    }
}
