using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Repository;

namespace Mc.ClientUser.Business
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBuisinessAndRepositoryContainer(this IServiceCollection services)
        {
            services.TryAddSingleton<OCRTemplateBusiness>();
            services.TryAddSingleton<AIReceiptVerifyBusiness>();

            services.AddRepositoryContainer();
            return services;
        }
    }
}
