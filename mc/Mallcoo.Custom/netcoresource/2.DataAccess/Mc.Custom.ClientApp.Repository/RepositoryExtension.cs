using MallCoo.Framework.MongoDB;
using Mc.Custom.ClientApp.Repository.Lease;
using Mc.Custom.BaseRepository.Mongo;
using Microsoft.Extensions.DependencyInjection;
using Mc.Custom.ClientApp.Repository.NoCarNotify;

namespace Mc.Custom.ClientApp.Repository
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
            services.AddSingleton<BookStatisticsRepo>();
            services.AddSingleton<LeaseItemInfoRepo>();
            services.AddSingleton<LeaseOrderRepo>();
            services.AddSingleton<AutoIncrementedRepo>();
            services.AddSingleton<NoPlateNoRecordRepo>();
            services.AddSingleton<CouponComboineConfigRepo>();
            services.AddSingleton<CouponComboineOrderRepo>();
            services.AddSingleton<MallExtentionConfigRepo>();
            #endregion
            return services;
        }
    }
}
