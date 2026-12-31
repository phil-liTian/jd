using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Business
{
    public static class GlobalAppContext
    {
        public static IServiceProvider ServiceProvider { get; set; }


        public static IServiceCollection ServicesCollection { get; set; }

    }
}
