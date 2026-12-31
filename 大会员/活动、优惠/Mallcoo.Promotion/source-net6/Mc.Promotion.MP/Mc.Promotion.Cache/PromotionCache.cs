using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Cache
{
    public class PromotionCache : PromotionCacheBase
    {
        #region Instance

        private static Lazy<PromotionCache> _instance = new Lazy<PromotionCache>(() => new PromotionCache());
        public static PromotionCache Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        private PromotionCache()
        {
        }

        #region 获取key对应的值数据
        /// <summary>
        /// 通过Key获取存储的value值
        /// </summary>
        /// <param name="key">【HD[YH]_PrmotionID_SessionID】</param>
        /// <returns></returns>
        public string GetAsync(string key)
        {
            var redisValue = base.Database.StringGet(key: key);
            return redisValue.ToString();
        }
        #endregion

        #region 判断key是否存在
        /// <summary>
        /// 判断key是否存在
        /// </summary>
        /// <param name="key">key</param>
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

        #region 插入HD_活动_场次剩余库存
        /// <summary>
        /// 设置活动场次剩余数量
        /// </summary>
        /// <param name="key">key【HD[YH]_PrmotionID_SessionID】</param>
        /// <param name="value">剩余数量</param>
        /// <param name="timeSpan">有效时间</param>
        /// <returns></returns>
        public bool SetAsync(string key, long value, TimeSpan timeSpan)
        {
            //return base.Set<long>(key, value, timeSpan);
            return base.Database.StringSet(key: key, value: value, expiry: timeSpan);
        }


        /// <summary>
        /// 设置场次名额增减数量
        /// </summary>
        /// <param name="key">key【HD[YH]_PrmotionID_SessionID】</param>
        /// <param name="value">增减名额</param>
        /// <returns></returns>
        public async Task<bool> SetAsync(string key, long value)
        {
            var result = await base.Database.StringIncrementAsync(key: key, value: value);
            if (result < 0)
            {
                await base.Database.StringIncrementAsync(key: key, value: -value);
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region 删除Key
        /// <summary>
        /// 删除Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool KeyDelete(string key)
        {
            return base.Database.KeyDelete(key: key);
        }

        #endregion

        /// <summary>
        /// key如果不存在则设置 返回false 则表示Key存在
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">不存在时设置的库存</param>
        /// <param name="ts">有效时间</param>
        /// <returns></returns>
        public bool IsKeyExists(string key, long value, TimeSpan ts)
        {
            /*意思时不存在时就设置，设置成功返回True,所以在返回True时代表此key不存在；false代表key存在 */
            return base.Database.StringSet(key: key, value: value, expiry: ts, when: StackExchange.Redis.When.NotExists);
        }

        /// <summary>
        ///  原子化操作库存
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">操作量</param>
        /// <returns></returns>
        public async Task<bool> SetIncrementAsync(string key, long value)
        {
            var result = await base.Database.StringIncrementAsync(key: key, value: value);
            if (result < 0)
            {
                await base.Database.StringIncrementAsync(key: key, value: -value);
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
