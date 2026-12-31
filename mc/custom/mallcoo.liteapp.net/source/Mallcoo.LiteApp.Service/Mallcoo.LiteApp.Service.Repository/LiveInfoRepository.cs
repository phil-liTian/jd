using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Service.Repository
{
    /// <summary>
    /// 直播信息数据
    /// </summary>
    [DependencyIoc(typeof(LiveInfoRepository))]
    public class LiveInfoRepository : LiteAppBaseRepository_Mongo<LiveInfo, long>
    {
        public async Task<Tuple<List<LiveInfo>, long>> GetPageLiveInfoList(string appId, long mallId,int pageSize, int pageIndex)
        {
            //除了禁播的状态104，其他都要返回，103和107状态同时要有回放视频才返回
            var filter = Filter.Eq(nameof(LiveInfo.IsDel), false) & Filter.Or(Filter.Eq(nameof(LiveInfo.LiveSatus), 101), Filter.Eq(nameof(LiveInfo.LiveSatus), 102), Filter.Eq(nameof(LiveInfo.LiveSatus), 103) & Filter.Eq(nameof(LiveInfo.IsExistReplay), true), Filter.Eq(nameof(LiveInfo.LiveSatus), 105), Filter.Eq(nameof(LiveInfo.LiveSatus), 106), Filter.Eq(nameof(LiveInfo.LiveSatus), 107) & Filter.Eq(nameof(LiveInfo.IsExistReplay), true));
            if (!string.IsNullOrEmpty(appId))
            {
                filter = filter & Filter.Regex(nameof(LiveInfo.AppId), appId);
            }
            if (mallId > 0)
            {
                filter = filter & Filter.Eq(nameof(LiveInfo.MallId), mallId);
            }
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Ascending(nameof(LiveInfo.Order)).Descending(nameof(LiveInfo.StartTime));
            var data = await this.GetListAsync(filter, null, sort, take, skip);
            var totalCount = await this.CountAsync(filter);
            return new Tuple<List<LiveInfo>, long>(data, totalCount);
        }

        public async Task<List<LiveInfo>>  GetMallLiveList(string appId, long mallId)
        {
            var filter = Filter.Eq(nameof(LiveInfo.IsDel), false) & Filter.Eq(nameof(LiveInfo.AppId), appId)  & Filter.Eq(nameof(LiveInfo.MallId), mallId)  & Filter.Eq(nameof(LiveInfo.LiveSatus), 101);
            var dataList = await this.GetListAsync(filter);
            return dataList;
        }
    }
}
