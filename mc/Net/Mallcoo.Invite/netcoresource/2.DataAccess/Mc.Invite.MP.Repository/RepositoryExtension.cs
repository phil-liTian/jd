using MallCoo.Framework.MongoDB;
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.MP.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Invite.ClientApp.Repository
{
    /// <summary>
    /// 数据仓储扩展类
    /// </summary>
    public static class RepositoryExtension
    {
        public static IServiceCollection AddMpRepositorys(this IServiceCollection services, MongoClientOptions option)
        {
            services.AddSingleton(option.GetType(), option);

            #region 注册数据仓储服务
            services.AddSingleton(typeof(CustomBaseRepository_Mongo<,>), typeof(CustomBaseRepository_Mongo<,>));
            services.AddSingleton<AutoIncrementedRepository>();
            services.AddSingleton<InvitingActivityRepository>();
            #endregion
            return services;
        }
    }
}
