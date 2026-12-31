using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.CheckTransaction
{
    public static class TransactionExtensions
    {
       
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddSingleton(typeof(LocalTransactionServer));
            return services;
        }
    }
}
