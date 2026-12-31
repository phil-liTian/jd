using StackExchange.Redis;

namespace Mc.PayCenter.Util.Cache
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
