using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 操作历史
    /// </summary>
    [DependencyIoc(typeof(HistoryRepository))]
    public class HistoryRepository : LiteAppBaseRepository_Mongo<History, long>
    {
        /// <summary>
        /// 新增操作历史
        /// </summary>
        /// <param name="history"></param>
        /// <returns></returns>
        public async Task AddOne(History history)
        {
            await this.InsertAsync(history);
        }

        /// <summary>
        /// 操作历史列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<History>> GetWxMiniAppHistories(long miniAppID, int pageSize, int pageIndex, MiniAppType miniAppType = MiniAppType.WxMini)
        {
            var result = new Pager<History>()
            {
                Data = new List<History>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(History.IsDel), false)
                & Filter.Eq(nameof(History.MiniAppID), miniAppID);

            //此处为兼容性代码，在后续的改造过程中，需要进行将这个地方的代码删掉
            if (miniAppType == MiniAppType.WxMini)
            {
                filter = filter & (Filter.In(nameof(History.MiniAppType), new MiniAppType[] { MiniAppType.WxMini, MiniAppType.None }));
            }
            else
            {
                filter = filter & Filter.Eq(nameof(History.MiniAppType), miniAppType);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(History.CreateTime));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        public async Task UpdateHistoryData()
        {
            for (int i = 0; i < 50; i++)
            {
                var result = await this.GetListAsync(limit: 1000, skip: 1000 * i);
                if (result.Count() == 0)
                {
                    break;
                }
                foreach (var item in result)
                {
                    if (item.MiniAppType == MiniAppType.None)
                    {
                        var filter = Filter.Eq(nameof(History.ID), item.ID);
                        var update = Update.Set(nameof(History.MiniAppType), MiniAppType.WxMini);
                        await this.FindOneAndUpdateAsync(filter, update);
                    }
                }
            }

        }

        public async Task<List<History>> GetReleaseHistories()
        {
            var filter = Filter.Eq(nameof(History.IsDel), false) & Filter.Eq(nameof(History.EventType), MiniAppEventType.Release);
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
