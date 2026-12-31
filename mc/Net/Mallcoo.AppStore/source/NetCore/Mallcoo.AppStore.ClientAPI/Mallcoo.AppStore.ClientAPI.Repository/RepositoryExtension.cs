using System;
using System.Linq;
using Mallcoo.AppStore.ClientAPI.Util;
using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Mallcoo.AppStore.ClientAPI.Repository
{
    /// <summary>
    /// RepositoryExtension
    /// </summary>
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositoryOptions(this IServiceCollection services)
        {
            Action<SP_AppStoreBaseRepositoryModel> SP_AppStore_options = app =>
            {
                app.ConnString = AppSettings.DBConfig.SP_AppStore.ConnString;
                app.DbName = AppSettings.DBConfig.SP_AppStore.DbName;
                app.Sequence = new MongoSequence();
            };


            services.Configure(SP_AppStore_options);

            // 配置信息
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<SP_AppStoreBaseRepositoryModel>>().Value);

            return services;
        }

        /// <summary>
        /// 注册数据仓储服务
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddBasicRepositories(this IServiceCollection services)
        {
            #region 注册数据仓储服务
            var implementAssembly = typeof(PluginRepository).Assembly;
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Repository")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            return services;
        }
    }
}
