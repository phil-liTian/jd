using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 基于Redis主从模式的互斥锁
    /// </summary>
    public class RedisLockService
    {
        /// <summary>
        /// 是否已存在锁
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static async Task<bool> IsLock(string key)
        {
            return await RedisServiceClient.CacheInstance.ExistsAsync(key);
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
                flag = await RedisServiceClient.CacheInstance.SetAsync(key, guid, new TimeSpan(0, 0, 5));
                if (flag)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        await Task.Delay(10);
                        var redisValue = await RedisServiceClient.CacheInstance.GetAsync<string>(key);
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
                flag = await RedisServiceClient.CacheInstance.RemoveAsync(key);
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
