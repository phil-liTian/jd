using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Util.Cache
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
        /// 做一个简单的分布式锁,过期时间毫秒为单位
        /// </summary>
        /// <param name="key"></param>
        /// <param name="_expire">过期时间毫秒为单位</param>
        /// <returns></returns>
        ILockDistribute DistributedLock(string key, int _expire);
    }
}
