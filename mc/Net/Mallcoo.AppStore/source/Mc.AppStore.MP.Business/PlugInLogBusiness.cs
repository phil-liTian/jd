using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.Entity;

namespace Mc.AppStore.MP.Business
{
    /// <summary>
    /// 插件操作日志业务逻辑操作
    /// </summary>
    public class PlugInLogBusiness
    {
        /// <summary>
        /// 插件操作
        /// </summary>
        private static PlugInLogRepository plugInLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<PlugInLogRepository>();


        /// <summary>
        /// 新增或者编辑
        /// </summary>
        /// <param name="model"></param>
        /// <param name="isAdd"></param>
        /// <returns></returns>
        public static async Task Add(PluginLog model)
        {
            await plugInLogRepo.Add(model);
        }
    }
}
