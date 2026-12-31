using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace Mallcoo.AppStore.ClientAPI.Service
{
    /// <summary>
    /// ServiceExtension
    /// </summary>
    public static class ServiceExtension
    {
        public static IServiceCollection AddBasicServices(this IServiceCollection services)
        {
            #region 注册服务
            var implementAssembly = typeof(PluginService).Assembly;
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
