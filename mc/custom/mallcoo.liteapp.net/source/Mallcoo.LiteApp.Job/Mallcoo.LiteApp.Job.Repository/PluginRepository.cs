using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 插件
    /// </summary>
    [DependencyIoc(typeof(PluginRepository))]
    public class PluginRepository : LiteAppBaseRepository_Mongo<Plugin, long>
    {
        /// <summary>
        /// 获取所有启用的插件
        /// </summary>
        /// <returns></returns>
        public async Task<List<Plugin>> GetAllPlugines()
        {
            return await base.GetListAsync(x => x.IsDel == false && x.PluginState == PluginState.Enabled);
        }
    }
}
