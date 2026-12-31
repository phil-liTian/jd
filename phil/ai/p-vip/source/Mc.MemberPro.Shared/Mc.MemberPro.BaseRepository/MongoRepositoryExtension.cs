using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.MemberPro.BaseRepository
{
    /// <summary>
    /// 数据仓储扩展类
    /// </summary>
    public static class MongoRepositoryExtension
    {
        /// <summary>
        /// 注册数据仓储服务
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddBasicRepositories(this IServiceCollection services, System.Reflection.Assembly implementAssembly)
        {
            #region 注册数据仓储服务
            var implementTypes = implementAssembly.GetExportedTypes().Where(t => t.IsClass).ToList();
            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            return services;
        }
    }
}
