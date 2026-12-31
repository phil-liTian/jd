using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ConsoleApp1
{
    public class ServiceCollectionContainer
    {
        static ServiceCollectionContainer()
        {
            services = new ServiceCollection();
        }
        public static IServiceCollection services { get; set; }
    }
}