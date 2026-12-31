using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(PluginRepository))]
    public class PluginRepository : LiteAppBaseRepository_Mongo<Plugin, long>
    {
        /// <summary>
        /// 获取所有的插件
        /// </summary>
        /// <returns></returns>
        public async Task<List<Plugin>> GetAllPlugines()
        {
            return await base.GetListAsync(x => x.IsDel == false && x.PluginState == Enum.PluginState.Enabled);
        }
    }
}
