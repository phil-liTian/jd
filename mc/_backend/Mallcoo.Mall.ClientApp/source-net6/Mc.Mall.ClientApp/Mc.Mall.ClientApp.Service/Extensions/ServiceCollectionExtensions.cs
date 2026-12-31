using Mc.Mall.ClientApp.Business;
using Mc.Mall.ClientApp.Service.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            //注入Repo
            var repoDic = GetClassName("Mc.Mall.ClientApp.Repository", "Repo");
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }

            services.AddBusinessServices(configuration);

            //注入Service
            var serviceDic = GetClassName("Mc.Mall.ClientApp.Service", "Service");
            foreach (var item in serviceDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }

            services.Configure<RestaurantOptions>(options => configuration.GetSection("RestaurantOptions").Bind(options));

            return services;
        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(string assemblyName, string? endWith)
        {
            var result = new Dictionary<Type, Type>();
            if (!string.IsNullOrWhiteSpace(assemblyName))
            {
                //排除程序程序集中的接口、私有类、抽象类
                Assembly assembly = Assembly.Load(assemblyName);
                var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsSealed && !t.IsAbstract).ToList();
                //历遍程序集中的类
                foreach (var item in typeList)
                {
                    //返回以 ‘Service’ 结尾的类
                    if(endWith == null)
                    {
                        result.Add(item, item);
                    }
                    else if (item.FullName.EndsWith(endWith, StringComparison.CurrentCultureIgnoreCase))
                    {
                        result.Add(item, item);
                    }
                }
            }
            return result;
        }
    }
}
