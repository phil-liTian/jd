using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class RedisService
    {
        #region GetInstance
        private static Lazy<RedisService> _instance = new Lazy<RedisService>(() => new RedisService());

        public static RedisService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ShoppingMallRepository_Redis redis_Rep=> RepositoryContainer.Resolve<ShoppingMallRepository_Redis>();

        /// <summary>
        /// 加锁
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public bool LockTake(string value, string prefix, int seconds = 20) {
            return redis_Rep.LockTake(value, prefix, seconds);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="value"></param>
        /// <param name="prefix"></param>
        public void LockRelease(string value, string prefix) {
            try
            {
                redis_Rep.LockRelease(value, prefix);
            }
            catch (Exception ex)
            {

            }
        }

        public void SetVal(string key,int vlaue) {
            try
            {
                redis_Rep.SetVal(key, vlaue);
            }
            catch (Exception ex)
            {

            }
        }

        public int GetValue(string key) {
            try
            {
                int.TryParse(redis_Rep.GetVal(key),out int value);
                return value;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        /// <summary>
        /// 创建缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        public void SetStr(string key,string val) {
            try
            {
                redis_Rep.SetVal(key, val);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetStr(string key) {
            try
            {
               return redis_Rep.GetVal(key);
            }
            catch (Exception ex)
            {
                
            }
            return "";
        }
    }
}
