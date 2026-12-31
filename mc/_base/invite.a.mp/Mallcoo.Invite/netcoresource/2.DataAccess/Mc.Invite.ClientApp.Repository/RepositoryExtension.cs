using MallCoo.Framework.MongoDB;
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.ClientApp.Repository.Invite;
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
        public static IServiceCollection AddRepositorys(this IServiceCollection services, MongoClientOptions option)
        {
            services.AddSingleton(option.GetType(), option);

            #region 注册数据仓储服务
            services.AddSingleton(typeof(CustomBaseRepository_Mongo<,>), typeof(CustomBaseRepository_Mongo<,>));
            services.AddSingleton<InvitingRecordRepo>();
            services.AddSingleton<InvitingRewardRecordRepo>();
            services.AddSingleton<AutoIncrementedRepo>();
            #endregion
            return services;
        }
    }
}
