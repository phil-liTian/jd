using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{

    [DependencyIoc(typeof(HistoryService))]
    public class HistoryService
    {
        private HistoryRepository historyRep = GlobalAppContext.ServiceProvider.GetRequiredService<HistoryRepository>();

        /// <summary>
        /// 添加操作历史
        /// </summary>
        /// <returns></returns>
        public async Task AddHistory(long miniAppID, MiniAppEventType eventType, string createUserName,
            string version = "", string afterVersion = "", string desc = "")
        {
            var history = new History()
            {
                MiniAppID = miniAppID,
                EventType = eventType,
                CreateTime = DateTime.Now,
                Creator = createUserName,
                LastUpdateTime = DateTime.Now,
                Updator = createUserName,
                Version = version,
                AfterVersion = afterVersion,
                Desc = desc,
                MiniAppType = MiniAppType.WxMini
            };
            await historyRep.InsertAsync(history);
        }
    }
}
