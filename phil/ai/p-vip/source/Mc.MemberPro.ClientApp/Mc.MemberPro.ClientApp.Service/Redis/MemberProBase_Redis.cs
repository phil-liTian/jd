using Mc.MemberPro.BaseRepository;
using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.Redis
{
    public class MemberProBase_Redis : RedisCacheClient
    {
        //必须显示指定序列化包
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        /// <summary>
        /// 使用的DB
        /// </summary>
        private const int REDIS_DB = 0;

        /// <summary>
        /// shoppingMall业务的redis链接字符串
        /// </summary>
        private readonly static string Redis_Host = System.Configuration.ConfigurationManager.AppSettings[nameof(Redis_Host)];

        public MemberProBase_Redis() : base(Redis_Host, REDIS_DB, serializer)
        {

        }
    }
}
