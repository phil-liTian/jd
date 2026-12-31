using Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus;
using Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus.QueueTac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MeiWeiOptions>(options => configuration.GetSection("MeiWei").Bind(options));
            services.AddSingleton<MeiWeiQueTac>();
            services.AddSingleton<MeiWeiBuYongDengFoodLib>();
            services.AddSingleton<QueueFactory>();

            return services;
        }
    }
}
