using Mc.Mall.Enum;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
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

        /// <summary>
        /// 获取APP列表
        /// </summary>
        /// <param name="devID"></param>
        /// <returns></returns>
        public Task<List<App>> GetListByDevID(long devID, long? mallID=null)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(App.DeveloperInfoID), devID), Filter.Eq(nameof(App.State), Status.Normal));

            if(mallID.HasValue && mallID>0)
            {
                filter= Filter.And(filter, Filter.Eq(nameof(App.MallID), mallID.Value));
            }

            return this.GetListAsync(filter);
        }
    }
}
