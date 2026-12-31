using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Entity;

namespace Mc.AppStore.MP.Repository
{
    /// <summary>
    /// 插件操作日志数据库操作
    /// </summary>
    public class PlugInLogRepository : AppStoreBaseRepository_Mongo<PluginLog, string>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Add(PluginLog model)
        {
            await base.InsertAsync(model);
        }
    }
}
