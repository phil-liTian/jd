using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.Repository;
using Mc.Redeem.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.Gift.MP.Service
{
    public  static class ServiceExtension
    {
        public static IServiceCollection AddBasicServices(this IServiceCollection services)
        {
            services.AddRepositoryOptions(options =>
            {
                options.ConnString = DBConfigHelp.MongoDB_MP_Gift;
                options.DbName = "SP_Gift";
                options.Sequence = new MongoSequence();
            });

            services.AddBasicRepositories();
            services.AddRedeemBasicRepositories();
            #region 注册数据仓储服务
            var implementAssembly = Assembly.GetExecutingAssembly();
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Service")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddScoped(implementType);
            }
            #endregion

            return services;
        }
    }
}
