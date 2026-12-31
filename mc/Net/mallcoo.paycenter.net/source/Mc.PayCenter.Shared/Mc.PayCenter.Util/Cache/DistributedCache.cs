namespace Mc.PayCenter.Util.Cache
{
    /// <summary>
    /// 分布式缓存，默认缓存实例为redis
    /// </summary>
    public interface IDistributedCache
    {
        /// <summary>
        /// 设置key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="timespan"></param>
        bool Set(string key, string data, TimeSpan timespan);

        bool Set(Dictionary<string, string> dict, TimeSpan timespan);

        /// <summary>
        /// setnx命令，用作一段时间只能有一个功能执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="timespan"></param>
        bool SetNx(string key, string data, TimeSpan timespan);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        string Get(string key);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        long Decre(string key, long count);

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        bool Exist(string key);

        /// <summary>
        /// 判断集合中是否存在某个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        List<string> GetSetAll(string key);
        /// <summary>
        /// 设置过期时间
        /// </summary>
        /// <param name="key"></param>
        /// <param name="timespan"></param>
        /// <returns></returns>
        bool SetupExpire(string key, TimeSpan timespan);
        /// <summary>
        /// 判断集合中是否存在某个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool SetExist(string key, string value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        bool KeyDelete(string key);

        /// <summary>
        /// 集合添加某个元素
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool SetAdd(string key, string value);

        /// <summary>
        /// 哈希异步增加字段值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<long> HashIncrementAsync(string key, string hashField, long count);

        /// <summary>
        /// 哈希异步减少字段值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<long> HashDecrementAsync(string key, string hashField, long count);

        /// <summary>
        /// 获取Hash字段值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        string HashGet(string key, string hashField);

        /// <summary>
        /// 判断哈希是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        bool HashExist(string key, string hashField);

        /// <summary>
        /// 删除Hash值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <returns></returns>
        bool HashDelete(string key, string hashField);

        /// <summary>
        /// 设置Hash值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="hashValue"></param>
        /// <param name="timespan"></param>
        /// <returns></returns>
        bool HashSet(string key, string hashField, string hashValue, TimeSpan timespan);
        /// <summary>
        /// 做一个简单的分布式锁,过期时间毫秒为单位
        /// </summary>
        /// <param name="key"></param>
        /// <param name="_expire">过期时间毫秒为单位</param>
        /// <returns></returns>
        ILockDistribute DistributedLock(string key, int _expire);
    }
}
