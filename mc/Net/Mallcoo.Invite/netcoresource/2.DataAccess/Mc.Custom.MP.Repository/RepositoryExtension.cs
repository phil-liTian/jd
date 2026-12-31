using MallCoo.Framework.MongoDB;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.MP.Repository.Lease;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 数据仓储扩展类
    /// </summary>
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositorys(this IServiceCollection services, MongoClientOptions option)
        {
            services.AddSingleton(option.GetType(), option);

            #region 注册数据仓储服务
            services.AddSingleton(typeof(CustomBaseRepository_Mongo<,>), typeof(CustomBaseRepository_Mongo<,>));
            services.AddSingleton<BookStatisticsRepository>();
            services.AddSingleton<LeaseItemInfoRepository>();
            services.AddSingleton<LeaseOrderRepository>();
            services.AddSingleton<LeaseConfigRepository>();
            services.AddSingleton<MallExtentionConfigRepository>();
            #endregion
            return services;
        }
    }
}
