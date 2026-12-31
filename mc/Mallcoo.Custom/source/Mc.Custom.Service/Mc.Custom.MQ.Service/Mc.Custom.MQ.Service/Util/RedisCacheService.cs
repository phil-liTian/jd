using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.CacheClient;

namespace Mc.Custom.MQ.Service.Util
{

    public class RedisServiceClient
    {
        private RedisCacheService redisCacheService;

        #region RedisServiceClient instance
        private static Lazy<RedisServiceClient> _instance = new Lazy<RedisServiceClient>(() => new RedisServiceClient());

        public static RedisCacheService CacheInstance
        {
            get
            {
                return _instance.Value.redisCacheService;
            }
        }

        private RedisServiceClient()
        {
            redisCacheService = new RedisCacheService();
            redisCacheService.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        #endregion
    }

    public class RedisCacheService : RedisCacheClient
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Cache_Custom"];
        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["Cache_Custom_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    db = int.Parse(dbStr);
                }
                return db;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public RedisCacheService() :
            base(connectionString, database)
        {
        }

        public async Task<T> GetCache<T>(string key, Func<T> fun, long Minutes = 10, bool isLook = false)
        {
            var t = await GetAsync<T>(key);
            if (isLook)
            {
                return t;
            }
            if (t != null)
            {
                return t;
            }
            else
            {
                var result = fun();
                await SetAsync(key, result, TimeSpan.FromMinutes(Minutes));
                return result;
            }
        }

        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeOffset"></param>
        /// <returns></returns>
        public async Task<T> TryGetAsync<T>(string key, Func<Task<T>> func, DateTimeOffset dateTimeOffset)
        {
            var cache = await GetAsync<T>(key);
            if (cache == null)
            {
                cache = await func();
                await SetAsync(key, cache, dateTimeOffset);
            }
            return cache;
        }
        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeAt"></param>
        /// <returns></returns>
        public async Task<T> TryGetAsync<T>(string key, Func<Task<T>> func, DateTime dateTimeAt)
        {
            return await TryGetAsync(key, func, new DateTimeOffset(dateTimeAt));
        }
        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeAt"></param>
        /// <returns></returns>
        public async Task<T> TryGetAsync<T>(string key, Func<Task<T>> func, TimeSpan timespan)
        {
            var cache = await GetAsync<T>(key);
            if (cache == null)
            {
                cache = await func();
                await SetAsync(key, cache, timespan);
            }
            return cache;
        }

        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeAt"></param>
        /// <returns></returns>
        public async Task<T> TryGetAndRefreshAsync<T>(string key, Func<Task<T>> func, TimeSpan timespan)
        {
            var cache = await GetAsync<T>(key);
            if (cache == null)
            {
                cache = await func();
                await SetAsync(key, cache, timespan);
            }
            else
            {
                //更新缓存
                await SetAsync(key, cache, timespan);
            }
            return cache;
        }


        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存(Json字符串存储)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeOffset"></param>
        /// <returns></returns>
        public async Task<T> TryGetByJsonAsync<T>(string key, Func<Task<T>> func, DateTimeOffset dateTimeOffset)
        {
            string json = await GetAsync<string>(key);
            if (string.IsNullOrWhiteSpace(json))
            {
                var data = await func();
                json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                await SetAsync(key, json, dateTimeOffset);
                return data;
            }
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }
        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存(Json字符串存储)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="dateTimeAt"></param>
        /// <returns></returns>
        public async Task<T> TryGetByJsonAsync<T>(string key, Func<Task<T>> func, DateTime dateTimeAt)
        {
            return await TryGetByJsonAsync(key, func, new DateTimeOffset(dateTimeAt));
        }

        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存(Json字符串存储)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="timespan"></param>
        /// <returns></returns>
        public async Task<T> TryGetByJsonAsync<T>(string key, Func<Task<T>> func, TimeSpan timespan)
        {
            string json = await GetAsync<string>(key);
            if (string.IsNullOrWhiteSpace(json))
            {
                var data = await func();
                if (timespan.Ticks == 0)
                {
                    return data;
                }
                json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                await SetAsync(key, json, timespan);
                return data;
            }
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
        }
        /// <summary>
        /// 尝试获取缓存，没有则写入新缓存(Json字符串存储)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name="minute">有效期：分钟</param>
        /// <returns></returns>
        public async Task<T> TryGetByJsonAsync<T>(string key, Func<Task<T>> func, int minute)
        {
            return await TryGetByJsonAsync(key, func, TimeSpan.FromMinutes(minute));
        }
    }
}
