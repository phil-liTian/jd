using Mc.Tuan.Util;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Util
{
    public static class IOCRegister
    {
        public static IServiceCollection InitIOCRegister(this IServiceCollection services, IConfiguration configuration)
        {
            List<string> assemblies = new List<string>();
            configuration.Bind("Dependency", assemblies);
            DependencyRegistor.Register(services, assemblies.ToArray());
            return services;
        }
    }
}