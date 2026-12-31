using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository
{
    public static class RepositoryContainer
    {
        private static string defaultAssemblyName = Assembly.GetAssembly(typeof(RepositoryContainer))?.GetName()?.Name;
        private static List<string> repoSuffixCollection = new() { "Repo", "Repository", "RepositoryAsync", "Redis" };
        private static readonly List<string> BaseTypeNameSuffixList = new List<string>()
        { "MallBaseRepository_Mongo", "MallCustomBaseRep_Mongo", "MallBaseReaderRepository_Mongo", "MallOpenBaseRepository_Mongo", "MallBaseRepository_Redis","Object","ShoppingMallBaseRepository_Mongo","ShoppingMallBaseLogRepository_Mongo","ShoppingMallBaseRepositoryAsync_Mongo" ,"McProductBaseRepository_Mongo"};
        private static IServiceProvider serviceProvider { get; set; }

        public static T Resolve<T>() where T : class
        {
            if (serviceProvider == null)
            {
                throw new InvalidOperationException($"未初始化 {nameof(RepositoryContainer)}");
            }
            return (T)serviceProvider.GetService(typeof(T));
        }

        /// <summary>
        /// 注入Repo初始化服务（兼容旧版RepositoryContainer）
        /// </summary>
        /// <param name="services"></param>
        /// <param name="assemblyName">Repo所在程序集名称</param>
        /// <param name="repoSuffix">Repo类名后缀</param>
        /// <returns></returns>
        public static IServiceCollection AddRepositoryContainer(this IServiceCollection services, string assemblyName = "", params string[] repoSuffix)
        {
            if (string.IsNullOrWhiteSpace(assemblyName))
            {
                assemblyName = defaultAssemblyName;
            }
            if (repoSuffix != null)
            {
                foreach (var suffix in repoSuffix)
                {
                    if (!string.IsNullOrWhiteSpace(suffix) && !repoSuffixCollection.Contains(suffix))
                    {
                        repoSuffixCollection.Add(suffix);
                    }
                }
            }
            //注入Repo
            foreach (var suffix in repoSuffixCollection)
            {
                var repositories = GetClassName(assemblyName, suffix);
                foreach (var item in repositories)
                {
                    services.AddSingleton(item.Value, item.Key);
                }
            }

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
                // 排除程序程序集中的接口、私有类、抽象类
                Assembly assembly = Assembly.Load(assemblyName);
                var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsAbstract).ToList();
                // 遍历程序集中的类
                foreach (var item in typeList)
                {
                    // 返回以{endWith}结尾的类
                    if (string.IsNullOrWhiteSpace(endWith))
                    {
                        result.Add(item, item);
                    }
                    else if (item.FullName.ToLower().EndsWith(endWith.ToLower(), StringComparison.CurrentCultureIgnoreCase) && BaseTypeNameSuffixList.Exists(x => item.BaseType.Name.Contains(x)))
                    {
                        result.Add(item, item);
                    }
                }
            }
            return result;
        }
    }
}
