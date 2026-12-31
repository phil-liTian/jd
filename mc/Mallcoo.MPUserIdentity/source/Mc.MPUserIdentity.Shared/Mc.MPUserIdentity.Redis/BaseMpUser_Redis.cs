using Raven.CacheClient;
using Raven.Serializer;

namespace Mc.MPUserIdentity.Redis
{
    public class BaseMpUser_Redis : RedisCacheClient
    {
        private static string redisHost = System.Configuration.ConfigurationManager.AppSettings["MpUser_Redis_Host"];

        private static int database
        {
            get
            {
                int db = 0;
                var dbStr = System.Configuration.ConfigurationManager.AppSettings["MpUser_Redis_DB"];
                if (!string.IsNullOrWhiteSpace(dbStr))
                {
                    int.TryParse(dbStr, out db);
                }
                return db;
            }
        }
        //此行为新加代码，必须显示指定一下序列化包，且在构造函数中传入
        private static readonly IDataSerializer serializer = SerializerFactory.Create(SerializerType.MsgPackCli);

        public BaseMpUser_Redis() : base(redisHost, database)
        {

        }

    }
}