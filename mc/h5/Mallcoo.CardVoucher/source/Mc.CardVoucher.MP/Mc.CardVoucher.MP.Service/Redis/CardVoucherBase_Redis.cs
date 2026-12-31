using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Redis
{
    public class CardVoucherBase_Redis : RedisCacheClient
    {
        protected const string CONNECTION_NAME = "RedisDB_Coupon";

        //必须显示指定序列化包
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        public CardVoucherBase_Redis()
            : base(connectionString: ConfigurationManager.AppSettings[CONNECTION_NAME], serializer: serializer)
        {

        }
    }
}
