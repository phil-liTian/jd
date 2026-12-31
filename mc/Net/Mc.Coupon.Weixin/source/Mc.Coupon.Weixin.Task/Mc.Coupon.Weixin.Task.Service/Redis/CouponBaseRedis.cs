using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.Redis
{
    /// <summary>
    /// redis基础类
    /// </summary>
    public class CouponBaseRedis : RedisCacheClient
    {
        protected const string CONNECTION_NAME = "RedisDB_Coupon";

        //必须显示指定序列化包
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        public CouponBaseRedis()
            : base(connectionString: ConfigurationManager.ConnectionStrings[CONNECTION_NAME].ConnectionString, serializer: serializer)
        {

        }
    }
}
