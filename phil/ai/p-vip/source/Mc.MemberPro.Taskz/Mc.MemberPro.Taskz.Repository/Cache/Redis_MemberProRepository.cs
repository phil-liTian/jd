using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Taskz.Repository.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository
{
    public class Redis_MemberProRepository: Redis_MemberProBaseRepository
    {
        private readonly string lockedKeyForamt = "MemberPro_{0}_{1}";

        /// <summary>
        /// 锁定用户提交订单的操作
        /// </summary>
        /// <param name="value">用户UID</param>
        /// <returns></returns>
        public bool LockeTake(string value, string prefix, int seconds = 20)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyForamt, prefix, value);
            return base.Database.LockTake(key, value, new TimeSpan(0, 0, seconds));
        }

        /// <summary>
        /// 解锁用户提交订单的操作
        /// </summary>
        /// <param name="value">UID</param>
        /// <returns></returns>
        public bool LockRelease(string value, string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                throw new Exception("请设置并发锁前缀");
            }
            string key = string.Format(lockedKeyForamt, prefix, value);
            return base.Database.LockRelease(key, value);
        }

        public bool SetVal(string key, int val)
        {
            return base.Database.StringSet(key, val);
        }
        public bool SetVal(string key, long val)
        {
            return base.Database.StringSet(key, val);
        }
        public bool SetVal(string key, string val)
        {
            return base.Database.StringSet(key, val);
        }

        public bool RemoveKey(string key)
        {
            return base.Database.KeyDelete(key);
        }

        public string GetVal(string key)
        {
            return base.Database.StringGet(key);
        }
    }
}
