using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Code
{
    /// <summary>
    /// 内存缓存管理类
    /// </summary>
    public static class MemoryCacheManager
    {
        private static readonly MemoryCache _cache = MemoryCache.Default;

        /// <summary>
        /// 获取缓存项
        /// </summary>
        /// <typeparam name="T">缓存数据类型</typeparam>
        /// <param name="key">缓存键</param>
        /// <returns>缓存的数据，如果不存在则返回null</returns>
        public static T Get<T>(string key) where T : class
        {
            if (string.IsNullOrEmpty(key))
                return null;

            return _cache.Get(key) as T;
        }

        /// <summary>
        /// 设置缓存项
        /// </summary>
        /// <typeparam name="T">缓存数据类型</typeparam>
        /// <param name="key">缓存键</param>
        /// <param name="value">缓存值</param>
        /// <param name="expiration">过期时间间隔</param>
        public static void Set<T>(string key, T value, TimeSpan expiration) where T : class
        {
            if (string.IsNullOrEmpty(key) || value == null)
                return;

            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.Add(expiration)
            };

            _cache.Set(key, value, policy);
        }

        /// <summary>
        /// 设置缓存项（指定绝对过期时间）
        /// </summary>
        /// <typeparam name="T">缓存数据类型</typeparam>
        /// <param name="key">缓存键</param>
        /// <param name="value">缓存值</param>
        /// <param name="absoluteExpiration">绝对过期时间</param>
        public static void Set<T>(string key, T value, DateTime absoluteExpiration) where T : class
        {
            if (string.IsNullOrEmpty(key) || value == null)
                return;

            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = absoluteExpiration
            };

            _cache.Set(key, value, policy);
        }

        /// <summary>
        /// 移除缓存项
        /// </summary>
        /// <param name="key">缓存键</param>
        public static void Remove(string key)
        {
            if (string.IsNullOrEmpty(key))
                return;

            _cache.Remove(key);
        }

        /// <summary>
        /// 检查缓存项是否存在
        /// </summary>
        /// <param name="key">缓存键</param>
        /// <returns>如果存在返回true，否则返回false</returns>
        public static bool Exists(string key)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            return _cache.Contains(key);
        }

        /// <summary>
        /// 获取缓存项数量
        /// </summary>
        /// <returns>缓存项数量</returns>
        public static long GetCount()
        {
            return _cache.GetCount();
        }

        /// <summary>
        /// 清理过期的缓存项
        /// </summary>
        /// <param name="percent">清理百分比，默认50%</param>
        public static void Trim(int percent = 50)
        {
            _cache.Trim(percent);
        }

        /// <summary>
        /// 生成标准缓存键
        /// </summary>
        /// <param name="keyParts">键的组成部分</param>
        /// <returns>格式化的缓存键</returns>
        public static string GenerateKey(params object[] keyParts)
        {
            if (keyParts == null || keyParts.Length == 0)
                return string.Empty;

            return string.Join("_", keyParts);
        }
    }
}
