using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// ServiceExtension
    /// </summary>
    public static class ServiceExtension
    {
        public static IServiceCollection AddBasicServices(this IServiceCollection services)
        {
            #region 注册数据仓储服务
            var implementAssembly = typeof(ActivityAutoRefundService).Assembly;
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Service")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            return services;
        }
    }
}
