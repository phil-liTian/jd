using Newtonsoft.Json;

namespace Mallcoo.Aliyun.OnsMq.Core.Model
{
    public class ConfigHelper
    {
        public static BaseMqConfig GetMqConfig()
        {
            //从json 反序列化 出配置实体
            string json =
                "{ \"ProducerConfig\": { \"Type\": 1, \"GroupId\": \"PID_bigdata_new\", \"Topics\": [{ \"Mallcoo_mq_test\": \"*\" }] }, \"ConsumerConfig\": { \"Type\": 2, \"GroupId\": \"CID_bigdata_new\", \"Topics\": [{ \"Mallcoo_mq_test\": \"*\" }] } }";
            return JsonConvert.DeserializeObject<BaseMqConfig>(json);
        }
    }
}