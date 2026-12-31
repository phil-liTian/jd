namespace Mc.PayCenter.IService
{
    public interface ICacheService
    {
        long IncByKey(string key);

        /// <summary>
        /// 做一个简单的分布式锁
        /// </summary>
        /// <returns></returns>
        ILockDistribute DistributedLock(string key, TimeSpan lockSpan);
    }

    public interface ILockDistribute : IDisposable
    {
        bool GetLockResult();
    }

}
