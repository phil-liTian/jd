using StackExchange.Redis;

namespace Mc.PayCenter.Util.Cache
{
    /// <summary>
    /// redis cache类
    /// </summary>
    [DependencyIoc(typeof(IDistributedCache))]
    public class RedisDistributedCache : IDistributedCache
    {
        public IDatabase database = null;

        public RedisDistributedCache()
        {
            ConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(GlobalConfigContainerUtil.Instance().Redis_PayCenter);
            database = connectionMultiplexer.GetDatabase(int.Parse(GlobalConfigContainerUtil.Instance().Redis_PayCenter_DB));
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
        /// 判断是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Exist(string key)
        {
            return database.KeyExists(key);
        }


        /// <summary>
        /// 获取集合所有成员
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<string> GetSetAll(string key)
        {
            List<string> result = new List<string>();

            var data = database.SetMembers(key).ToList();

            foreach (var item in data)
            {
                result.Add(item);
            }
            return result;
        }



        /// <summary>
        /// 判断集合中是否存在某个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool SetExist(string key, string value)
        {
            return database.SetContains(key, value);
        }

        /// <summary>
        /// 集合添加某个元素
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool SetAdd(string key, string value)
        {
            return database.SetAdd(key, value);


        }

        public bool KeyDelete(string key)
        {
            return database.KeyDelete(key);
        }



        /// <summary>
        /// 获取Hash字段值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string HashGet(string key, string hashField)
        {
            return database.HashGet(key, hashField);
        }

        /// <summary>
        /// 哈希异步增加字段值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<long> HashIncrementAsync(string key, string hashField,long count)
        {
            return await database.HashIncrementAsync(key, hashField,count);
        }

        /// <summary>
        /// 哈希异步减少字段值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<long> HashDecrementAsync(string key, string hashField, long count)
        {
            return await database.HashDecrementAsync(key, hashField, count);
        }

        /// <summary>
        /// 判断哈希是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool HashExist(string key, string hashField)
        {
            return database.HashExists(key, hashField);
        }

        /// <summary>
        /// 删除Hash值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <returns></returns>
        public bool HashDelete(string key, string hashField)
        {
            return database.HashDelete(key, hashField);
        }



        /// <summary>
        /// 设置过期时间
        /// </summary>
        /// <param name="key"></param>
        /// <param name="timespan"></param>
        /// <returns></returns>
        public bool SetupExpire(string key, TimeSpan timespan)
        {
            return database.KeyExpire(key, timespan);
        }



        /// <summary>
        /// 设置Hash值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashField"></param>
        /// <param name="hashValue"></param>
        /// <param name="timespan"></param>
        /// <returns></returns>
        public bool HashSet(string key, string hashField, string hashValue, TimeSpan timespan)
        {
            bool needAddExpire = false;
            if (!database.KeyExists(key))
            {
                needAddExpire = true;
            }
            var result = database.HashSet(key, hashField, hashValue, When.NotExists);
            if (result && needAddExpire && timespan != null && timespan.TotalSeconds > 0)
            {
                database.KeyExpire(key, timespan);
            }
            return result;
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
            TimeSpan _lockSpan = new TimeSpan(0, 0, 0, 0, _expire);
            return new DistributedLock(database, key, _lockSpan);
        }
    }
}
