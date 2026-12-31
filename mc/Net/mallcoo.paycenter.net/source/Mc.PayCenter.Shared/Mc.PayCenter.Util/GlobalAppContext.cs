using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Util
{
    public static class GlobalAppContext
    {
        public static IServiceProvider ServiceProvider { get; set; }

        public static IServiceCollection ServicesCollection { get; set; }

    }
}
