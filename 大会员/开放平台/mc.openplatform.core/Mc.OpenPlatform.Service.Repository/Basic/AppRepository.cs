using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.Basic
{
    /// <summary>
    /// 应用--异步仓储
    /// </summary>
    public class AppRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<App, string>
    {
        /// <summary>
        /// 通过应用ID查询应用信息
        /// </summary>
        /// <param name="AppID">应用ID</param>
        /// <returns></returns>
        public Task<App> GetByAppID(string AppID)
        {
            return this.GetAsync(AppID);
        }

        #region 获取所有应用
        /// <summary>
        /// 获取所有应用
        /// </summary>
        /// <returns></returns>
        public async Task<List<App>> GetAppList()
        {
            var data = await this.GetListAsync(); ;
            return data;
        }

        #endregion
    }
}
