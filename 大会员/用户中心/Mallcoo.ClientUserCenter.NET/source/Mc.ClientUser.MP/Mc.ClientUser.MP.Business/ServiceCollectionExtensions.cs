using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.Business
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBuisinessAndRepositoryContainer(this IServiceCollection services)
        {
            services.TryAddSingleton<MemberBusiness>();
            services.TryAddSingleton<MemberCardBusiness>();
            services.TryAddSingleton<OCRTemplateBusiness>();
            services.TryAddSingleton<CardVoucherBusiness>();
            services.TryAddSingleton<AIReceiptVerifyBusiness>();
            services.TryAddSingleton<MallCardSettingBusiness>();

            // 
            services.AddRepositoryContainer();

            return services;
        }
    }
}
