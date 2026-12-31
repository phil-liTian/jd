using ShoppingMall.Repository.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.ClientApp.Repository.Redis
{
    public class ShoppingRepository_Redis : ShoppingMallBaseRepository_Redis
    {

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="obj"></param>
        /// <param name="expireTime"></param>
        /// <returns></returns>
        public bool SaveData<T>(string key, T obj, TimeSpan expireTime)
        {
            if (obj == null) { return false; }
            string jsonStr = JsonConvert.SerializeObject(obj);
            return base.Database.StringSet(key, jsonStr, expireTime);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetData<T>(string key) {
            if (string.IsNullOrWhiteSpace(key)) { return default(T); }
            var jsonStr= base.Database.StringGet(key);
            if (string.IsNullOrWhiteSpace(jsonStr)) { return default(T); }
            var obj= JsonConvert.DeserializeObject<T>(jsonStr, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            });

            return obj;
        }
    }
}
