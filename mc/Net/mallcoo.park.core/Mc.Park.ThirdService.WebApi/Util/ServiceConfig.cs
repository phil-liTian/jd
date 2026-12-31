using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Raven.Message.Kafka.Impl.Configuration.Simple;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using Raven.Serializer;
using System.Configuration;

namespace Mc.Park.ThirdService.WebApi.Util
{
    public static class ServiceConfig
    {
        public static void Init(this IServiceCollection services)
        {
            var systemID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
            var systemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];

            Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAct = (response, context, trace) =>
            {
                IEnumerable<string> values = null;
                response.RequestMessage?.Headers?.TryGetValues("RP-time", out values);
                string nginxResTime = values?.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            };

            //用户中心初始化
            string UserUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_User_Standard"];
            var rpcClient_user = new RpcHttpClient(UserUrl, timeout: 3000);
            rpcClient_user.RegistTracing(systemID, systemName, environmentType, TraceExtensionAct);
            ClientUser.Service.StandardClient.APIClient.Init(rpcClient_user);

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
        }

    }
}