using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.Redis
{
    /// <summary>
    /// redis业务基础类
    /// </summary>
    public class ShoppingMallBaseRepository_Redis : RedisCacheClient
    {
        /// <summary>
        /// 使用的DB
        /// </summary>
        private const int REDIS_DB = 0;

        /// <summary>
        /// shoppingMall业务的redis链接字符串
        /// </summary>
        private readonly static string ShoppingMall_Redis_Host = System.Configuration.ConfigurationManager.AppSettings[nameof(ShoppingMall_Redis_Host)];

        /// <summary>
        /// 构造函数中初始化
        /// </summary>
        public ShoppingMallBaseRepository_Redis() : base(ShoppingMall_Redis_Host, REDIS_DB)
        {

        }
    }
}
