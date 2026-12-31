using Mc.Mall.ClientApp.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动优惠Redis仓储
    /// </summary>
    public class PromotionSessionRepo_Redis: PromotionBaseRepository_Redis
    {
        #region 查询Redis中键是否存在
        ///// <summary>
        ///// 判断用户Redis是否存在
        ///// </summary>
        ///// <param name="key"></param>
        ///// <returns></returns>
        //public bool IsKeyExists(string key)
        //{
        //    var findRedisValue = base.Database.StringGet(key: key);
        //    if (findRedisValue.HasValue)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        /// <summary>
        /// key如果不存在则设置
        /// </summary>
        /// <param name="key">场次key</param>
        /// <param name="value">不存在时设置的库存</param>
        /// <param name="ts">有效时间</param>
        /// <returns></returns>
        public bool IsKeyExists(string key, int value, TimeSpan ts)
        {
            /*意思时不存在时就设置，设置成功返回True,所以在返回True时代表此key不存在；false代表key存在 */
            return base.Database.StringSet(key: key, value: value, expiry: ts, when: StackExchange.Redis.When.NotExists);
        }
        #endregion

        /// <summary>
        /// false代表key存在
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="ts"></param>
        /// <returns></returns>
        public bool SetKeyValue(string key,string value,TimeSpan ts)
        {
            /*意思是不存在时就设置，设置成功返回True,所以在返回True时代表此key不存在；false代表key存在 */
            return base.Database.StringSet(key: key, value: value, expiry: ts, when: StackExchange.Redis.When.NotExists);
        }

        /// <summary>
        /// 判断key是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool IsKeyExists(string key)
        {
            return base.Database.KeyExists(key: key);
        }

        public string GetKeyValue(string key)
        {
            return base.Database.StringGet(key: key);
        }

        #region 设置用户Redist
        /// <summary>
        /// 设置用户Redist
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="ts"></param>
        public void SetSessionUserRedis(string key,long value,TimeSpan ts)
        {
            base.Database.StringSet(key: key, value: value, expiry: ts);
        }
        #endregion

        public bool IsHaveValue(string key)
        {
            var result = base.Database.StringIncrement(key: key, value: -1);
            if(result<0)
            {
                base.Database.StringIncrement(key: key, value: 1);
                return false;
            }
            else
            {
                base.Database.StringIncrement(key: key, value: 1);
                return true;
            }
        }

        #region 操作场次数量
        /// <summary>
        /// 操作场次数量
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public bool OperationSessionCount(string key,int value)
        {
          var result =  base.Database.StringIncrement(key: key, value: value);
            if (result < 0)
            {
                base.Database.StringIncrement(key: key, value: -value);
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region 锁用户防止多次提交
        /// <summary>
        ///  锁用户防止多次提交
        /// </summary>
        /// <param name="key"></param>
        /// <param name="lockeValue"></param>
        /// <returns></returns>
        public bool LockeTake(string key,long lockeValue)
        {
            //锁定时间
            TimeSpan expiry = new TimeSpan(0, 0, 10);
            return  base.Database.LockTake(key, lockeValue, expiry);
        }

        /// <summary>
        /// 解锁用户报名的操作
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public bool LockRelease(string key, long lockeValue)
        {
            return base.Database.LockRelease(key, lockeValue);
        }

        #endregion

        /// <summary>
        /// 删除Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool DelRedisKey(string key)
        {
            return base.Database.KeyDelete(key);
        }


    }
}
