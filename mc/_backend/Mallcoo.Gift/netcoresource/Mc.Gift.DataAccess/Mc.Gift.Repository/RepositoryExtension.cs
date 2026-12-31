using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.Gift.Repository
{
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositoryOptions(this IServiceCollection services,
          Action<MongoClientOptions> options)
        {
            services.Configure(options);

            // 数据库配置信息
            services.AddSingleton(
                resolver => resolver.GetRequiredService<IOptions<MongoClientOptions>>().Value);

            return services;
        }

        public static IServiceCollection AddBasicRepositories(this IServiceCollection services)
        {
            services.AddSingleton(typeof(GiftDataAccess));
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
