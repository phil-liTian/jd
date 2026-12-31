using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.MQ
{
    public static class MQExtensions
    {
        /// <summary>
        /// 注册RabbitMq基础组件
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddSingleton(typeof(MQClient));
            return services;
        }
    }
}
