using System.Reflection;

namespace Mc.Gift.Service.API.Job
{
    public static class JobExtension
    {
        public static IServiceCollection AddBasicJobs(this IServiceCollection services)
        {
            #region 注册数据仓储服务
            var implementAssembly = Assembly.GetExecutingAssembly();
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && (t.Name.EndsWith("Job")|| t.Name.EndsWith("Service"))).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddScoped(implementType);
            }
            #endregion

            return services;
        }
    }
}
