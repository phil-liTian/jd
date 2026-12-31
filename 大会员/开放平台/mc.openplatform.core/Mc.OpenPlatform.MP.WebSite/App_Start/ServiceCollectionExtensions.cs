using MallCoo.Framework.MongoDB;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.Doc;
using Mc.OpenPlatform.MP.Service;
using Mc.OpenPlatform.Repository.ElasticSearch;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Mc.OpenPlatform.MP.WebSite
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {

            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { "Mc.OpenPlatform.MP.Repository" }, new List<string> { "Repository", "RepositoryAsync" });
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            services.AddSingleton(typeof(APILogESRepository));
            services.AddSingleton(typeof(APILogService));

            // 文档平台
            services.AddSingleton(typeof(DocUserRepositoryAsync));
            services.AddSingleton(typeof(DocRealNameRepositoryAsync));
            services.AddSingleton(typeof(DocFeedbackRepositoryAsync));

            return services;
        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(List<string> assemblyNames, List<string> endWiths)
        {
            var result = new Dictionary<Type, Type>();
            if (assemblyNames.Count>0)
            {
                foreach (var assemblyName in assemblyNames)
                {
                    //排除程序程序集中的接口、私有类、抽象类
                    Assembly assembly = Assembly.Load(assemblyName);
                    var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsSealed && !t.IsAbstract).ToList();
                    //历遍程序集中的类
                    foreach (var item in typeList)
                    {
                        //返回以 ‘Service’ 结尾的类
                        if (endWiths.Count == 0)
                        {
                            result.Add(item, item);
                        }
                        else {
                            foreach (var endWith in endWiths)
                            {
                                if (item.FullName.EndsWith(endWith, StringComparison.CurrentCultureIgnoreCase))
                                {
                                    result.Add(item, item);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
    }
}
