using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace Mallcoo.LiteApp.Business.Cache
{
    public class DistributedLock : ILockDistribute
    {
        private IDatabase database;
        private string redisKey;
        private string token;
        private bool lockResult = false;
        public DistributedLock(IDatabase _database, string key, TimeSpan lockSpan)
        {
            database = _database;
            token = Guid.NewGuid().ToString();
            redisKey = key;
            lockResult = _database.LockTake(redisKey, token, lockSpan);
        }

        public bool GetLockResult()
        {
            return lockResult;
        }

        public void Dispose()
        {
            database.LockRelease(redisKey, token);
        }
    }

}
