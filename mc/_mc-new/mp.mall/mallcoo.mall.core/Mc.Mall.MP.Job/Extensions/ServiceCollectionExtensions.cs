using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace Mc.Mall.MP.Job
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { "Mallcoo.Mall.Repository" }, "Sync");

            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }

            var repoDic1 = GetClassName(new List<string> { "Mallcoo.Mall.Repository" }, "Repository");
            foreach (var item in repoDic1)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            return services;     
        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(List<string> assemblyNames, string? endWith)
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
            }
            return result;
        }
    }
}
