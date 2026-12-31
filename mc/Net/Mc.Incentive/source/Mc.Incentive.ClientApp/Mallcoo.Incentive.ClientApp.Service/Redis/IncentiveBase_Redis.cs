using Raven.CacheClient;
using Raven.Serializer;

namespace Mc.Incentive.ClientApp.Service.Redis
{
    public class IncentiveBase_Redis : RedisCacheClient
    {
        /// <summary>
        /// 使用的DB
        /// </summary>
        private const int REDIS_DB = 0;

        /// <summary>
        /// shoppingMall业务的redis链接字符串
        /// </summary>
        private readonly static string Incentive_Redis_Host = System.Configuration.ConfigurationManager.AppSettings[nameof(Incentive_Redis_Host)];

        //必须显示指定序列化包
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        /// <summary>
        /// 构造函数中初始化
        /// </summary>
        public IncentiveBase_Redis() : base(Incentive_Redis_Host, REDIS_DB, serializer)
        {

        }
    }
}
