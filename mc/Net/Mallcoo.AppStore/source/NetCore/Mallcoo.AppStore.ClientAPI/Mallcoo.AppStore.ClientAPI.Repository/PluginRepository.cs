using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.AppStore.ClientAPI.Code;
using Mallcoo.AppStore.Entity;

namespace Mallcoo.AppStore.ClientAPI.Repository
{

	public class PluginRepository : SP_AppStoreBaseRepository_Mongo<Plugin, long>
    {
        public PluginRepository(SP_AppStoreBaseRepositoryModel model) : base(model)
        {

        }

        /// <summary>
        /// 查询插件列表
        /// </summary>
        /// <param name="pluginTypeID">一级分类ID</param>
        /// <param name="subPluginTypeID">二级分类ID</param>
        /// <param name="IsHotPlugin"></param>
        /// <param name="PluginIDS"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Plugin>> GetPluginList(string pluginTypeID, string subPluginTypeID,bool isHotPlugin,List<long>pluginIDS, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e =>e.Status==PlugInStatus.Normal);

            if (isHotPlugin)
            {
                filter = Filter.And(filter, Filter.Where(e => pluginIDS.Contains(e.ID)));
            }
            else 
            {
                if (!string.IsNullOrEmpty(pluginTypeID) && !string.IsNullOrEmpty(subPluginTypeID))
                {
                    filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID && e.SubPluginTypeID == subPluginTypeID));
                }
                else if (!string.IsNullOrEmpty(pluginTypeID) && string.IsNullOrEmpty(subPluginTypeID))
                {
                    filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID));
                }
            }

            var sort = Sort.Descending(e => e.Rank);
            var list = await base.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 查询插件信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="serialNo"></param>
        /// <returns></returns>
        public async Task<Plugin> GetPluginInfo(long? id, string serialNo)
        {
            var filter = Filter.Where(e => e.Status != PlugInStatus.Delete || e.Status != PlugInStatus.Freezed);
            if (id.HasValue)
            {
                filter = Filter.Where(e => e.ID == id);
            }
            if (!string.IsNullOrEmpty(serialNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.SerialNo == serialNo));
            }
            return await base.GetAsync(filter);
        }
    }
}
