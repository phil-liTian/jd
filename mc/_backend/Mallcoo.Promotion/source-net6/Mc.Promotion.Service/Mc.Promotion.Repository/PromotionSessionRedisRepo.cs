using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 活动优惠Redis仓储
    /// </summary>
    public class PromotionSessionRedisRepo : PromotionBaseRepository_Redis
    {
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

        #region 查询Redis中键是否存在
        /// <summary>
        /// 判断用户Redis是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool IsKeyExists(string key)
        {
            var findRedisValue = base.Database.StringGet(key: key);
            if (findRedisValue.HasValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 设置用户Redist
        /// <summary>
        /// 设置用户Redist
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="ts"></param>
        public void SetSessionUserRedis(string key, long value, TimeSpan ts)
        {
            base.Database.StringSet(key: key, value: value, expiry: ts);
        }
        #endregion

        #region 操作场次数量
        /// <summary>
        /// 操作场次数量
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void OperationSessionCount(string key, int value)
        {
            base.Database.StringIncrement(key: key, value: value);
        }
        #endregion

        #region 操作场次数量
        /// <summary>
        /// 操作场次数量
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public bool IsOperationSessionCount(string key, int value)
        {
            var result = base.Database.StringIncrement(key: key, value: value);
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
    }
}
