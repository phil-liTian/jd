using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository.Cache
{
    /// <summary>
    ///  redis业务基础类
    /// </summary>
    public class Redis_MemberProBaseRepository : RedisCacheClient
    {
        /// <summary>
        /// 使用的DB
        /// </summary>
        private const int REDIS_DB = 0;

        /// <summary>
        /// shoppingMall业务的redis链接字符串
        /// </summary>
        private readonly static string Redis_Host = System.Configuration.ConfigurationManager.AppSettings[nameof(Redis_Host)];

        /// <summary>
        /// 构造函数中初始化
        /// </summary>
        public Redis_MemberProBaseRepository() : base(Redis_Host, REDIS_DB)
        {

        }

    }
}
