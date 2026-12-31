using System;
using System.Linq;
using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Common;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Mc.Settlement.Repository
{
    /// <summary>
    /// 数据仓储扩展类
    /// </summary>
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositoryOptions(this IServiceCollection services, MongoDBSetting mongodbsetting)
        {
            #region 注释
            //Action<MallMongoClientOptions> options = app =>
            //{
            //    app.ConnString = config.GetConnectionString("MongoDB_CRM");
            //    if (config.GetSection("appSettings")["IsCloudCRMGroupCRM"] == "1")
            //    {
            //        app.DbName = "SP_CRM";
            //    }
            //    else
            //    {
            //        app.DbName = "SP_CloudCRM";
            //    }


            //    app.Sequence = new MongoSequence();
            //};
            //services.Configure(options);


            //// 配置信息
            //services.AddSingleton(
            //    resolver => resolver.GetRequiredService<IOptions<MallMongoClientOptions>>().Value);


            #endregion

            Action<RepositoryModel> options = app =>
            {
                app.ConnString = mongodbsetting.ConnString;
                app.DbName = mongodbsetting.DbName;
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
            //services.AddSingleton(typeof(MallDataAccess));
            //services.AddSingleton(typeof(MallCardRepository));

            #region 注册数据仓储服务
            var implementAssembly = typeof(CashPoolingRepository).Assembly;
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Repository")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }

            #region 注释

            //var interfaceAssembly = typeof(MallRepository).Assembly;
            //var implementAssembly = typeof(MallRepository).Assembly;

            //var interfaceTypes = interfaceAssembly.GetExportedTypes().Where(t =>
            //    t.IsClass && t.Name.EndsWith("Repository")).ToList();
            //var implementTypes = implementAssembly.GetExportedTypes()
            //    .Where(t => t.IsClass && t.Name.EndsWith("Repository")).ToList();

            //foreach (var interfaceType in interfaceTypes)
            //{
            //    var type = interfaceType.Name;
            //    var query = implementTypes.Where(t => t.GetInterface(type) != null).ToList();
            //    switch (query.Count)
            //    {
            //        case 1:
            //        {
            //            var implementType = query.Single();
            //            services.AddTransient(interfaceType, implementType);
            //            break;
            //        }
            //        case 0:
            //            throw new Exception($"接口{interfaceType}找不到实现");
            //        default:
            //            throw new Exception($"接口{interfaceType}有多个实现");
            //    }
            //}

            #endregion

            #endregion

            return services;
        }
    }
}
