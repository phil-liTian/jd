using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.ClientApp.Service.Redis;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.Core
{
    /// <summary>
    /// 服务扩展类
    /// </summary>
    public static class ServiceExtension
    {
        /// <summary>
        /// service类后缀名
        /// </summary>
        private const string SERVICE_END_NAME = "Service";
        /// <summary>
        /// 注册网关服务
        /// </summary>
        /// <param name="services"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static IServiceCollection AddBasicService(this IServiceCollection services)
        {
            #region 注册数据仓储服务
            services.AddBasicRepositories(typeof(MemberPlusRepositoryAsync).Assembly);
            #endregion

            #region 注册service服务
            var implementAssembly = typeof(MemberPlusService).Assembly;
            var implementTypes = implementAssembly.GetExportedTypes().Where(t => t.IsClass && t.Name.EndsWith(SERVICE_END_NAME)).ToList();
            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            services.AddSingleton<OrderAsync_Redis>();

            return services;
        }
    }
}
