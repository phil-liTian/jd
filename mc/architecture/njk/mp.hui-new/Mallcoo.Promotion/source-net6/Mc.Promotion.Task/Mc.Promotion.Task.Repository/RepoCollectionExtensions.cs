using MallCoo.Framework.MongoDB;
using Mc.Promotion.BaseRepository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// RepositoryExtension
    /// </summary>
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositoryOptions(this IServiceCollection services)
        {
            Action<RepositoryModel> options = app =>
            {
                app.ConnString = AppSettings.DBConfig.ConnString;
                app.DbName = AppSettings.DBConfig.DbName;
                app.Sequence = new MongoSequence();
            };
            services.Configure(options);

            // 配置信息
            services.AddSingleton<IRepositoryModel>(resolver => resolver.GetRequiredService<IOptions<RepositoryModel>>().Value);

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
            var implementAssembly = typeof(MallRepo).Assembly;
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
