using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Settlement.MP.WebSite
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