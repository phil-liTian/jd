using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(HistoryRepository))]
    public class HistoryRepository : LiteAppBaseRepository_Mongo<History, long>
    {
        /// <summary>
        /// 获取版本号最后一条记录的操作类型
        /// </summary>
        /// <returns></returns>
        public async Task<History> GetLastVersionType(long miniAppId, MiniAppType miniAppType)
        {
            var result = await this.GetAsync(Filter.Eq(nameof(History.MiniAppID), miniAppId) & Filter.Or(Filter.Eq(nameof(History.EventType), MiniAppEventType.Release), Filter.Eq(nameof(History.EventType), MiniAppEventType.VersionRollback)), sort: Sort.Ascending(nameof(History.LastUpdateTime)));
            return result;
        }
    }
}
