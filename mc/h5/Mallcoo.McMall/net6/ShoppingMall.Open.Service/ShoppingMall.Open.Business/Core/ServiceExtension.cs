using Microsoft.Extensions.DependencyInjection;
using ShoppingMall.Open.Business.Third;
using ShoppingMall.Open.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Core
{
    /// <summary>
    /// 服务扩展类
    /// </summary>
    public static class ServiceExtension
    {

        /// <summary>
        /// 注册网关服务
        /// </summary>
        /// <param name="services"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static IServiceCollection AddBasicService(this IServiceCollection services)
        {

            #region 注册service服务

            var implementAssembly = typeof(TiktokAppletBusiness).Assembly;
            var implementTypes = implementAssembly.GetExportedTypes().Where(t => t.IsClass && t.Name.EndsWith("Business")).ToList();
            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }

            services.AddSingleton<HttpClientWrapper>();
            services.AddSingleton<ShoppingServiceClient>();

            #endregion

            return services;
        }
    }
}
