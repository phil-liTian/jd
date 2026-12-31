using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(PluginService))]
    public class PluginService
    {
        private PluginRepository pluginRepo = GlobalAppContext.ServiceProvider.GetRequiredService<PluginRepository>();

        /// <summary>
        /// 获取所有启动的插件
        /// </summary>
        /// <returns></returns>
        public async Task<List<Plugin>> GetAllPlugines()
        {
            var pluginList = await pluginRepo.GetAllPlugines();
            return pluginList;
        }
    }
}
