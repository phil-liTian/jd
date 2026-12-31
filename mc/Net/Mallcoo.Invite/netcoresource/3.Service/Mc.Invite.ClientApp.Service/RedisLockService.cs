using Mc.Invite.Util;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service
{
    /// <summary>
    /// 基于Redis主从模式的互斥锁
    /// </summary>
    public class RedisLockService
    {
        private static RedisCacheClient CacheClient =>  ServiceContainer.Resolve<RedisCacheClient>();

        /// <summary>
        /// 是否已存在锁
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static async Task<bool> IsLock(string key)
        {
            return await CacheClient.ExistsAsync(key);
        }

        public static async Task LockStock(string redisKey, Func<Task> func, int Milliseconds = 500)
        {
            var isLock = await CacheClient.Database.LockTakeAsync(redisKey, 1, TimeSpan.FromMilliseconds(Milliseconds));
            while (!isLock)//未获取锁
            {
                isLock = await CacheClient.Database.LockTakeAsync(redisKey, 1, TimeSpan.FromMilliseconds(Milliseconds));
            }
            try
            {
                await func();
            }
            finally
            {
                await CacheClient.Database.LockReleaseAsync(redisKey, 1);
            }
        }


        public static async Task<bool> LockStock(string redisKey, Func<Task<bool>> func, int seconds = 500)
        {
            var isLock = await CacheClient.Database.LockTakeAsync(redisKey, 1, TimeSpan.FromSeconds(seconds));
            while (!isLock)//未获取锁
            {
                isLock = await CacheClient.Database.LockTakeAsync(redisKey, 1, TimeSpan.FromSeconds(seconds));
            }
            try
            {
                return await func();
            }
            finally
            {
                await CacheClient.Database.LockReleaseAsync(redisKey, 1);
            }
        }


        /// <summary>
        /// 获取锁
        /// </summary>
        /// <param name="key"></param>
        /// <param name="second">锁过期时间</param>
        /// <returns></returns>
        public static async Task<bool> GetLock(string key, int second = 5)
        {
            bool flag = false;
            if (!await IsLock(key))
            {
                string guid = Guid.NewGuid().ToString();
                flag = await CacheClient.SetAsync(key, guid, new TimeSpan(0, 0, 5));
                if (flag)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        await Task.Delay(10);
                        var redisValue = await CacheClient.GetAsync<string>(key);
                        if (redisValue == guid)
                        {
                            flag = true;
                            break;
                        }
                        else
                        {
                            flag = false;
                        }
                    }
                }
            }
            return flag;
        }

        /// <summary>
        /// 释放锁
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static async Task<bool> DisposableLock(string key)
        {
            bool flag = false;
            for (int i = 0; i < 3; i++)
            {
                flag = await CacheClient.RemoveAsync(key);
                if (flag)
                {
                    break;
                }
                await Task.Delay(10);
            }
            return flag;
        }

        /// <summary>
        /// 加锁运行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <param name="key"></param>
        /// <param name="second">超时时间 秒</param>
        /// <param name="isCancelTask">是否取消任务</param>
        /// <returns></returns>
        public static async Task<(bool, T)> LockRun<T>(Func<T> func, string key, int second = 5, bool isCancelTask = false)
        {
            //锁的过期时间比任务处理时间长1s
            if (await GetLock(key, (second + 1)))
            {
                var cancel = new System.Threading.CancellationTokenSource();
                var funcRes = Task.Run(func, cancel.Token);
                await Task.WhenAny(funcRes, Task.Delay(second * 1000));
                if (funcRes.IsCompleted)
                {
                    await DisposableLock(key);
                    return (true, funcRes.Result);
                }
                else
                {
                    if (isCancelTask)
                    {
                        cancel.Cancel();
                        try
                        {
                            cancel.Token.ThrowIfCancellationRequested();
                        }
                        catch
                        {
                            return (false, default(T));
                        }
                    }
                }
            }
            return (false, default(T));
        }
        /// <summary>
        /// 加锁运行
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <param name="key"></param>
        /// <param name="second"></param>
        /// <param name="isCancelTask"></param>
        /// <returns></returns>
        public static async Task<bool> LockRun(Action func, string key, int second = 5, bool isCancelTask = false)
        {
            if (await GetLock(key, (second + 1)))
            {
                var cancel = new System.Threading.CancellationTokenSource();
                var funcRes = Task.Run(func, cancel.Token);
                await Task.WhenAny(funcRes, Task.Delay(second * 1000));
                if (funcRes.IsCompleted)
                {
                    await DisposableLock(key);
                    return true;
                }
                else
                {
                    if (isCancelTask)
                    {
                        cancel.Cancel();
                        try
                        {
                            cancel.Token.ThrowIfCancellationRequested();
                        }
                        catch
                        {
                            return false;
                        }
                    }
                }
            }
            return false;
        }
    }
}
