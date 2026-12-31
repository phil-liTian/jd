using Mc.Settlement.Business;
using Mc.Settlement.Business.BusinessCashCenter.Tactics;
using Mc.Settlement.Business.BusinessCashCenter;
using Mc.Settlement.Utils;
using Microsoft.Extensions.Options;
using Raven.CacheClient;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mallcoo.Transfer.Service.Client;
using Raven.Rpc.HttpProtocol;
//using Mc.Settlement.MP.WebSite.Services;

namespace Mc.Settlement.MP.WebSite
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services, IConfiguration configuration)
        {

            // 空注入，解决MP中无ISettlementEnsure实现问题
            //services.TryAddSingleton<ISettlementEnsure, EmptySettlementEnsure>();

            //依赖注入
            services.Configure<MongoDBSetting>(configuration.GetSection("MongoDBSetting"));
            services.Configure<ONSSetting>(configuration.GetSection("ONSSetting"));
            services.Configure<ClientConfiguration>(configuration.GetSection("RedisSetting"));

            //mongodb
            var mongodbsetting = services.BuildServiceProvider().GetService<IOptions<MongoDBSetting>>().Value;
            Repository.RepositoryExtension.AddRepositoryOptions(services, mongodbsetting);
            Repository.RepositoryExtension.AddBasicRepositories(services);


            //service
            //Mc.Settlement.CheckTransaction.TransactionExtensions.AddService(services);
            BusinessExtensions.AddService(services);

            //cache
            Mc.Settlement.Cache.CacheExtensions.AddService(services);
            //rabbitmq
            Mc.Settlement.MQ.MQExtensions.AddService(services);

            //初始化raven.rpc.client
            var rpcHttpClientPay = new RpcHttpClient(WebConfig.SiteDomain_PayCenter, timeout: 5000);
            Mc.PayCenter.Client.PayService.Init(rpcHttpClientPay);

            var rpcHttpClientTrans = new RpcHttpClient(WebConfig.SiteDomain_Transfer, timeout: 5000);
            TransferAsyncClient.Init(rpcHttpClientTrans);
            return services;
        }
    }
}
