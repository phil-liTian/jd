using Mc.CatCoupon.Util;
using StackExchange.Redis;

namespace Mc.CatCoupon.API.Business
{
    public class DistributeHelper
    {
        readonly private IDatabase database;
        private static DistributeHelper distributeHelper;
        private static object @object = new object();

        private DistributeHelper()
        {
            ConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(GlobalConfigContainerUtil.Instance().Redis_CatCoupon);
            database = connectionMultiplexer.GetDatabase(int.Parse(GlobalConfigContainerUtil.Instance().Redis_CatCoupon_DB));
        }

        /// <summary>
        /// 做一个单例
        /// </summary>
        /// <returns></returns>
        public static DistributeHelper Instance()
        {
            if (distributeHelper == null)
            {
                lock (@object)
                {
                    if (distributeHelper == null)
                    {
                        distributeHelper = new DistributeHelper();
                    }
                }
            }
            return distributeHelper;
        }

        /// <summary>
        /// 做一个简单的分布式锁
        /// </summary>
        /// <returns></returns>
        public ILockDistribute DistributedLock(string key, TimeSpan lockSpan)
        {
            return new DistributedLock(database, key, lockSpan);
        }


        #region 手动加解分布式锁
        /// <summary>
        /// 获取分布式锁
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="lockTime"></param>
        /// <returns></returns>
        public async Task<bool> Lock(string key, string value, TimeSpan lockTime)
        {
            return await database.LockTakeAsync(key, value, lockTime);
        }

        /// <summary>
        /// 解除指定的分布式锁
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task LockRelease(string key, string value)
        {
            await database.LockReleaseAsync(key, value);
        }
        #endregion
    }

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

    public interface ILockDistribute : IDisposable
    {
        bool GetLockResult();
    }

}
