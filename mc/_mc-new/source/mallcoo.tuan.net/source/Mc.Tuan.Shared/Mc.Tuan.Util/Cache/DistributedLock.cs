using StackExchange.Redis;

namespace Mc.Tuan.Util.Cache
{
    public class DistributedLock : ILockDistribute
    {
        private IDatabase database;
        private string redisKey;
        private string token;
        private bool lockResult = false;
        public DistributedLock(IDatabase _database, string _key, int _expire)
        {
            database = _database;
            token = Guid.NewGuid().ToString();
            redisKey = _key;
            TimeSpan _lockSpan = new TimeSpan(0, 0, 0, 0, _expire);
            lockResult = _database.LockTake(redisKey, token, _lockSpan);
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
