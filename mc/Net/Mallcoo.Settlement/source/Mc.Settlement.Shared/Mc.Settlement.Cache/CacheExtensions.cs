using Microsoft.Extensions.DependencyInjection;
using Raven.CacheClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Cache
{
    public static class CacheExtensions
    {
        /// <summary>
        /// 注册Cache基础组件
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            //注册Redis组件
            services.AddSingleton<RedisCacheClient, RedisCacheClient>();
            services.AddSingleton(typeof(UniqueIndexCache));
            return services;
        }
    }
}
