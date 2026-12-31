using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class HistoryService
    {
        private HistoryRepository historyRep = GlobalAppContext.ServiceProvider.GetRequiredService<HistoryRepository>();

        /// <summary>
        /// 添加操作历史
        /// </summary>
        /// <param name="history"></param>
        /// <returns></returns>
        public async Task AddHistory(History history)
        {
            await historyRep.AddOne(history);
        }

        /// <summary>
        /// 添加操作历史
        /// </summary>
        /// <returns></returns>
        public async Task AddHistory(long miniAppID, MiniAppEventType eventType, string createUserName, string version = "", string afterVersion = "", string desc = "")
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
            await historyRep.AddOne(history);
        }

        public Task UpdateHistoryData()
        {
            return historyRep.UpdateHistoryData();
        }

        /// <summary>
        /// 添加操作历史
        /// </summary>
        /// <returns></returns>
        public async Task AddAliHistory(long miniAppID, MiniAppEventType eventType, string createUserName, string version = "", string afterVersion = "", string desc = "")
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
                MiniAppType = MiniAppType.AliMini
            };
            await historyRep.AddOne(history);
        }

        /// <summary>
        /// 添加操作历史
        /// </summary>
        /// <returns></returns>
        public async Task AddYunshanfuHistory(long miniAppID, MiniAppEventType eventType, string createUserName, string version = "", string afterVersion = "", string desc = "")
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
                MiniAppType = MiniAppType.YunshanfuMini
            };
            await historyRep.AddOne(history);
        }

        /// <summary>
        /// 获取当前版本的上一个版本，获取操作历史的倒数第二个版本
        /// </summary>
        /// <param name="miniAppID"></param>
        /// <returns></returns>
        public async Task<string> GetLastestHistoryReleaseVersion(long miniAppID)
        {
            var historyList = await historyRep.GetListAsync(x => x.MiniAppID == miniAppID
                                && x.EventType == MiniAppEventType.Release
                                && x.IsDel == false
                                && (x.MiniAppType == MiniAppType.None || x.MiniAppType == MiniAppType.WxMini), null, x => x.CreateTime, SortType.Descending);
            if (historyList != null && historyList.Count > 1)
            {
                return historyList[1].Version;
            }
            return null;
        }

        /// <summary>
        /// 获取当前版本的上一个版本，获取操作历史的倒数第二个版本
        /// </summary>
        /// <param name="miniAppID"></param>
        /// <returns></returns>
        public async Task<string> GetAliLastestHistoryReleaseVersion(long miniAppID)
        {
            var historyList = await historyRep.GetListAsync(x => x.MiniAppID == miniAppID
                                && x.EventType == MiniAppEventType.Release
                                && x.IsDel == false
                                && x.MiniAppType == MiniAppType.AliMini, null, x => x.CreateTime, SortType.Descending);
            if (historyList != null && historyList.Count > 1)
            {
                return historyList[1].Version;
            }
            return null;
        }

        public async Task<Pager<History>> GetWxMiniAppHistories(long miniAppID, int pageSize, int pageIndex)
        {
            return await historyRep.GetWxMiniAppHistories(miniAppID, pageSize, pageIndex);
        }

        public async Task<Pager<History>> GetAliMiniAppHistories(long miniAppID, int pageSize, int pageIndex)
        {
            return await historyRep.GetWxMiniAppHistories(miniAppID, pageSize, pageIndex, MiniAppType.AliMini);
        }

        public async Task<Pager<History>> GetYunshanfuMiniAppHistories(long miniAppID, int pageSize, int pageIndex)
        {
            return await historyRep.GetWxMiniAppHistories(miniAppID, pageSize, pageIndex, MiniAppType.YunshanfuMini);
        }

        public async Task<List<History>> GetReleaseHistories()
        {
            return await historyRep.GetReleaseHistories();
        }

    }
}
