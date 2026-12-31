using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mc.ClientUser.API.Business;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.ClientUser.API
{
    public static class RepositoryContainer
    {
        private static IServiceProvider serviceProvider { get; set; }

        public static T Resolve<T>() where T : class, new()
        {
            if (serviceProvider == null)
            {
                throw new InvalidOperationException("未初始化RepositoryContainer");
            }
            return serviceProvider.GetService<T>();
        }

        public static IServiceCollection AddRepositoryContainer(this IServiceCollection services)
        {
            //Assembly.GetExecutingAssembly().GetTypes().Where(x => x.GetInterfaces().Contains(typeof(MongoBaseRepository<T, K>)));
            //注入Repo
            var repoDic = GetClassName("Mc.ClientUser.API.Repository", "Repo");
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            // !!! 非标准Repo单例类
            services.AddSingleton<AIReceiptVerifyBusiness>();
            //MongoBaseRepository
            serviceProvider = services.BuildServiceProvider();

            return services;
        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(string assemblyName, string endWith)
        {
            var result = new Dictionary<Type, Type>();
            if (!string.IsNullOrWhiteSpace(assemblyName))
            {
                //排除程序程序集中的接口、私有类、抽象类
                Assembly assembly = Assembly.Load(assemblyName);
                var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsAbstract).ToList();
                //历遍程序集中的类
                foreach (var item in typeList)
                {
                    //返回以 ‘Service’ 结尾的类
                    if (endWith == null)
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
