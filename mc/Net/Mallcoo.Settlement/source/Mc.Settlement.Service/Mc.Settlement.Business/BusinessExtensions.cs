using Mc.Settlement.Business.BusinessCashCenter;
using Mc.Settlement.Business.BusinessCashCenter.Tactics;
using Mc.Settlement.Business.MQPub;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business
{
    public static class BusinessExtensions
    {
        /// <summary>
        /// 注册RabbitMq基础组件
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            //services.AddSingleton(typeof(ONSHelper));
            services.AddSingleton(typeof(CashPlatformBussiness));
            services.AddSingleton(typeof(CashPoolingBusiness));
            services.AddSingleton(typeof(PlatformAccountBussiness));
            services.AddSingleton(typeof(BusinessCashFactary));
            services.AddSingleton(typeof(BusinessCashContext));
            //services.AddScoped(typeof(BusinessCashSuper));
            services.AddSingleton(typeof(BusinessCashDetailTac));
            services.AddSingleton(typeof(BusinessUseDetailTac));
            services.AddSingleton(typeof(BusinessUsePub));
            services.AddSingleton(typeof(MallSettlement_BusinessUsePub));
            services.AddSingleton(typeof(SaleManage_BusinessUsePub));
            return services;
        }
    }
}
