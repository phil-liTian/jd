using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Redis
{
    /// <summary>
    /// redis基础类
    /// </summary>
    public class CouponBaseRedis : RedisCacheClient
    {
        protected const string CONNECTION_NAME = "RedisDB_Coupon";

        public CouponBaseRedis()
            : base(connectionString: ConfigurationManager.AppSettings[CONNECTION_NAME])
        {

        }
    }
}
