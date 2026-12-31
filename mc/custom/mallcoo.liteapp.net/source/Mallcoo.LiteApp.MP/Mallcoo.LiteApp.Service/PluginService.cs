using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class PluginService
    {
        private PluginRepository pluginRepo = GlobalAppContext.ServiceProvider.GetRequiredService<PluginRepository>();

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="pageSize">页记录</param>
        /// <param name="pageIndex">页码</param>
        /// <returns></returns>
        public async Task<Tuple<List<Plugin>, long>> GetPageList( int pageSize = 10, int pageIndex = 1)
        {
            var result = await pluginRepo.GetList_Async(pageIndex, pageSize);
            return result;
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(Plugin entity)
        {
            await pluginRepo.AddAsync(entity);
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Update(Plugin entity)
        {
            await pluginRepo.UpdateOne(entity);
        }


        /// <summary>
        ///  删除
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Delete(long id, string updator)
        {
            await pluginRepo.DelAsync(id, updator);
        }

        /// <summary>
        ///  获取某个插件
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Plugin> GetPlugin(long id)
        {
            var result = await pluginRepo.GetByID(id);
            return result;
        }

        public async Task<List<Plugin>> GetAllPlugines()
        {
            var result = await pluginRepo.GetAllPlugines();
            return result;
        }
    }
}
