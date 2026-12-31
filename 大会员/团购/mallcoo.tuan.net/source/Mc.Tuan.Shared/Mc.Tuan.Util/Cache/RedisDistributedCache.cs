using StackExchange.Redis;
using System.Configuration;

namespace Mc.Tuan.Util.Cache
{
    /// <summary>
    /// redis cache类
    /// </summary>
    public class RedisDistributedCache : IDistributedCache
    {
        public IDatabase database = null;

        public RedisDistributedCache()
        {
            ConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(GlobalConfigContainerUtil.Instance().Tuan_Redis);
            database = connectionMultiplexer.GetDatabase(int.Parse(GlobalConfigContainerUtil.Instance().Tuan_RedisDB));
        }

        /// <summary>
        /// 设置key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public bool Set(string key, string data, TimeSpan timespan)
        {
            //string value = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            var result = database.StringSet(key, data, timespan);
            return result;
        }

        /// <summary>
        /// setnx命令，用作一段时间只能有一个功能执行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="timespan"></param>
        public bool SetNx(string key, string data, TimeSpan timespan)
        {
            //string value = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            var result = database.StringSet(key, data, timespan, When.NotExists);
            return result;
        }

        /// <summary>
        /// 设置多个key
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public bool Set(Dictionary<string, string> dict, TimeSpan timespan)
        {
            var batch = database.CreateBatch();
            foreach (var item in dict)
            {
                //var result = JsonConvert.SerializeObject(item.Value);
                batch.StringSetAsync(item.Key, item.Value, timespan);
            }
            batch.Execute();
            return true;
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(string key)
        {
            var value = database.StringGet(key);
            if (!value.HasValue)
            {
                return null;//表示没有存过值
            }
            return value;
        }

        /// <summary>
        /// 减少值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="count"></param>
        public long Decre(string key, long count)
        {
            return database.StringDecrement(key, count);
        }


        /// <summary>
        /// 做一个简单的分布式锁,过期时间毫秒为单位
        /// </summary>
        /// <param name="key"></param>
        /// <param name="_expire">过期时间毫秒为单位</param>
        /// <returns></returns>
        public ILockDistribute DistributedLock(string key, int _expire)
        {

            if (_expire <= 0)
            {
                _expire = 1000;
            }
            return new DistributedLock(database, key, _expire);
        }
    }
}
