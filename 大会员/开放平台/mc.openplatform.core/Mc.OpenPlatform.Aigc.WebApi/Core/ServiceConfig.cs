using Mc.OpenPlatform.Aigc.WebApi.Core;
using Raven.Message.Kafka.Impl.Configuration.Simple;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Serializer;
using System.ComponentModel;

namespace Mc.Openplatform.Aigc.WebApi.Core
{
    public class ServiceConfig
    {
        public static void Init()
        {
            int timeout = 5 * 1000;//接口超时时间

            #region 初始化开放平台服务        
            var openRpc = new RpcHttpClient(WebConfig.Service_Open, timeout: timeout);
            openRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OpenPlatform.Client.Auth.Client.APIClient.Init(openRpc);
            #endregion

            #region 初始化开放平台服务V2      
            var open2Rpc = new RpcHttpClient(WebConfig.Service_Open2, timeout: 25 * 1000);
            open2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OpenPlatform.Service2.Client.APIClient.Init(open2Rpc);
            #endregion

            #region kfk init
            var clientConfig = new Raven.Message.Kafka.Impl.Configuration.Simple.ClientConfig();
            Mallcoo.AspNetCore.ConfigurationManager.AppSettings.Bind("KafkaClientConfig", clientConfig);
            clientConfig.Brokers = new List<BrokerConfig> { new BrokerConfig {
               Name=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Name"],
               Uri=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Uri"],
               SerializerType=SerializerType.NewtonsoftJson,
               Topics=new List<TopicConfig> { new TopicConfig
               {
                   Name=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Topics:0:Name"],
                   SerializerType= SerializerType.NewtonsoftJson,
                   ProducerConfig=new Raven.Message.Kafka.Impl.Configuration.App.ProducerConfig {
                     acks= int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Topics:0:ProducerConfig:acks"])
                   }
               } }
            } };
            Raven.Message.Kafka.Client.LoadConfig(clientConfig);
            #endregion
        }
    }
}
