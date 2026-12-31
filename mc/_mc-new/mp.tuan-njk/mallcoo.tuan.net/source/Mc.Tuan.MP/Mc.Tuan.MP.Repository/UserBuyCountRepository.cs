using Mc.Tuan.Config;
using Mc.Tuan.Util;
using StackExchange.Redis;

namespace Mc.Tuan.MP.Repository
{
    [DependencyIoc(typeof(UserBuyCountRepository))]
    public class UserBuyCountRepository
    {
        ConnectionMultiplexer _redis = null;

        string _hashName = "tuan_buycount_";

        public UserBuyCountRepository() : this(ConfigContainer.Tuan_Redis, ConfigContainer.Tuan_RedisDB) { }
        int _db = 0;
        public UserBuyCountRepository(string connectStr, int db)
        {
            _db = db;
            try
            {
                _redis = ConnectionMultiplexer.Connect(connectStr);
            }
            catch
            {

            }
        }

        public async Task<int> IncreBuyCountAsync(long tuanId, long userId, int buyCount)
        {
            var db = GetDB();
            long count = await db.HashIncrementAsync(GetHashName(tuanId), GetHashField(tuanId, userId), buyCount);
            return (int)count;
        }

        public async Task<int> DecreBuyCountAsync(long tuanId, long userId, int buyCount)
        {
            var db = GetDB();
            long count = await db.HashDecrementAsync(GetHashName(tuanId), GetHashField(tuanId, userId), buyCount);
            return (int)count;
        }

        IDatabase GetDB()
        {
            return _redis.GetDatabase(_db);
        }

        string GetHashField(long tuanId, long userId)
        {
            return userId.ToString();
        }

        string GetHashName(long tuanId)
        {
            return _hashName + tuanId;
        }
    }
}
