using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Options;
using System.Reflection;
using System.Text;

namespace Mc.Mall.MP.WebSite
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
 
            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { "Mc.Mall.MP.Repository" , "Mc.Mall.SharedRepository", "Mc.BI.Library" , "Mc.Mall.MP.Business" }, new List<string> { "Repository", "Repo", "RepositoryAsync", "Business" });
            foreach (var item in repoDic)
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
        private static Dictionary<Type, Type> GetClassName(List<string> assemblyNames, List<string> endWiths)
        {
            var result = new Dictionary<Type, Type>();
            if (assemblyNames.Count > 0)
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
                        else
                        {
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
