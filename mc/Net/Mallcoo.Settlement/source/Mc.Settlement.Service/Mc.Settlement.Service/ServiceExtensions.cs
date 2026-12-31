//using Mc.Settlement.Business.Interface;
using Mc.Settlement.Service.MQSubscribe;
//using Mc.Settlement.Service.ONSConsume;
using Mc.Settlement.Service.TaskService;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service
{
    public static class ServiceExtensions
    {
        /// <summary>
        /// 注册Service
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            //services.AddSingleton<ISettlementEnsure,SettlementEnsure>();
            services.AddSingleton(typeof(BusinessUseSub));
            services.AddSingleton(typeof(MallSettlementService));
            services.AddSingleton(typeof(CheckTransactionService));
            services.AddSingleton(typeof(CheckTransactionHandler));
            services.AddSingleton(typeof(SaleManegeProduceService));
            services.AddSingleton(typeof(TestService));

            return services;
        }
    }
}
