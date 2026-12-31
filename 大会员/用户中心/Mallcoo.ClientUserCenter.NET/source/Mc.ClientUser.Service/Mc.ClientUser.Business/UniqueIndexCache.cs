using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StackExchange.Redis;
using Mc.ClientUser.Cache;

namespace Mc.ClientUser.Business
{
    /// <summary>
    ///唯一索引cache 解决接口连续重复调用问题
    /// </summary>
    public class UniqueIndexCache
    {

        private CacheBase CacheBase;
        #region Instance

        private static Lazy<UniqueIndexCache> _instance = new Lazy<UniqueIndexCache>(() => new UniqueIndexCache());
        public static UniqueIndexCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private UniqueIndexCache()
        {
            CacheBase = new CacheBase();
            //CacheBase.ConnectionMultiplexer.PreserveAsyncOrder = false;
        }
        /// <summary>
        /// 判断缓存是否存在
        /// </summary>
        /// <param name="bus">1:User，2:MallCard，3:UpdateBonus,4:Consume,5:MallCardSNS,6:LightUser,7:CRMReturnConsume,8:ActiveBonus,9:WxMemberOpenCardNotify,10:AddUserSNSInfo,11:AddWXOpenidAndMimi</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> Exist(int bus, string key, int seconds = 2)
        {
            string cache_Key = "UniqueIndexCacche:";
            switch (bus)
            {
                case 1:
                    cache_Key += "User:";
                    break;
                case 2:
                    cache_Key += "MallCard:";
                    break;
                case 3:
                    cache_Key += "UpdateBonus";
                    break;
                case 4:
                    cache_Key += "Consume";
                    break;
                case 5:
                    cache_Key += "MallCardSNS";
                    break;
                case 6:
                    cache_Key += "LightUser";
                    break;
                case 7:
                    cache_Key += "CRMReturnConsume";
                    break;
                case 8:
                    cache_Key += "ActiveBonus";
                    break;
                case 9:
                    cache_Key += "WxMemberOpenCardNotify";
                    break;
                case 10:
                    cache_Key += "AddUserSNSInfo";
                    break;
                case 11:
                    cache_Key += "AddWXOpenidAndMimi";
                    break;
                case 12:
                    cache_Key += "RVTaskAdd";
                    break;
                case 13:
                    cache_Key += "ModifyVipBonusRevoke";
                    break;
                case 14:
                    cache_Key += "MemberCardConfigSync";
                    break;
                default:
                    return true;
            }

            cache_Key += key;

            TimeSpan expiry = new TimeSpan(0, 0, seconds);
            var lockstate = await CacheBase.Database.LockTakeAsync(cache_Key, "lock", expiry);
            if (!lockstate)
            {
                return true;
            }
            return false;
            //var rv = await CacheBase.Database.StringGetAsync(cache_Key);
            //if (rv.HasValue)
            //{
            //    return true;
            //}
            //else
            //{
            //    CacheBase.Database.StringSet(cache_Key, "1", expiry: new TimeSpan(0, 0, 2));
            //    return false;
            //}
        }

        /// <summary>
        /// 判断缓存是否存在(十秒时间，用于防止并发操作)
        /// </summary>
        /// <param name="bus">1:ConsumeSubmit</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> ExistByTens(int bus, string key)
        {
            string cache_Key = "UniqueIndexCache:";
            switch (bus)
            {
                case 1:
                    cache_Key += "ConsumeSubmit";
                    break;
                case 2:
                    cache_Key += "MemberTool_AddMember";
                    break;
                case 3:
                    cache_Key += "Async_OpenCard";
                    break;
                default:
                    return true;
            }

            cache_Key += key;

            TimeSpan expiry = new TimeSpan(0, 0, 10);
            var lockState = await CacheBase.Database.LockTakeAsync(cache_Key, "lock", expiry);
            if (!lockState)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 判断缓存是否存在(24小时锁)
        /// </summary>
        /// <param name="bus">1:ChangeMobile</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> ExistByOneDays(int bus, string key)
        {
            string cache_Key = "UniqueIndexCache:";
            switch (bus)
            {
                case 1:
                    cache_Key += "ChangeMobile";
                    break;
                default:
                    return true;
            }

            cache_Key += key;

            TimeSpan expiry = new TimeSpan(24, 0, 0);
            var lockstate = await CacheBase.Database.LockTakeAsync(cache_Key, "lock", expiry);
            if (!lockstate)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 解锁(24小时锁)
        /// </summary>
        /// <param name="bus">1:ChangeMobile</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> RemoveByOneDays(int bus, string key)
        {
            string cache_Key = "UniqueIndexCache:";
            switch (bus)
            {
                case 1:
                    cache_Key += "ChangeMobile";
                    break;
                default:
                    return true;
            }

            cache_Key += key;

            return await CacheBase.Database.KeyDeleteAsync(cache_Key);
        }

        /// <summary>
        /// 解锁(10秒锁)
        /// </summary>
        /// <param name="bus">1:ChangeMobile</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> RemoveByTens(int bus, string key)
        {
            string cache_Key = "UniqueIndexCache:";
            switch (bus)
            {
                case 1:
                    cache_Key += "ConsumeSubmit";
                    break;
                case 2:
                    cache_Key += "MemberTool_AddMember";
                    break;
                case 3:
                    cache_Key += "Async_OpenCard";
                    break;
                default:
                    return true;
            }

            cache_Key += key;

            return await CacheBase.Database.KeyDeleteAsync(cache_Key);
        }
    }
}
