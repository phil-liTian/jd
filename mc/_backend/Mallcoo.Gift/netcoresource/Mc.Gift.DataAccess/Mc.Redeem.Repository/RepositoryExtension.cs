using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.Redeem.Repository
{
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRedeemBasicRepositories(this IServiceCollection services)
        {
            #region 注册数据仓储服务
            var implementAssembly = Assembly.GetExecutingAssembly();
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Repo")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            return services;
        }
    }
}
