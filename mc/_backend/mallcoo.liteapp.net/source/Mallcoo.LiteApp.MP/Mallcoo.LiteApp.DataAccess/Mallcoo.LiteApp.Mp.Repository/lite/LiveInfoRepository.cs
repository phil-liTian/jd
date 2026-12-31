using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess.lite
{
    [DependencyIoc(typeof(LiveInfoRepository))]
    public class LiveInfoRepository : LiteAppBaseRepository_Mongo<LiveInfo, long>
    {
        /// <summary>
        /// 新增直播间
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public async Task AddOne(LiveInfo app)
        {
            await this.InsertAsync(app);
        }

        public async Task<Pager<LiveInfo>> GetPageList(LiveInfo info, int pageSize, int pageIndex)
        {
            Pager<LiveInfo> result = new Pager<LiveInfo>()
            {
                Data = new List<LiveInfo>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(LiveInfo.IsDel), false);
            filter = filter & Filter.Eq(nameof(LiveInfo.MallId), info.MallId);
            
            if (!string.IsNullOrEmpty(info.AppId))
            {
                filter = filter & Filter.Eq(nameof(LiveInfo.AppId), info.AppId);
            }

            if (info.RoomId > 0)
            {
                filter = filter & Filter.Eq(nameof(LiveInfo.RoomId), info.RoomId);
            }

            if (!string.IsNullOrEmpty(info.RoomName))
            {
                filter = filter & Filter.Regex(nameof(LiveInfo.RoomName), info.RoomName);
            }
            if (!string.IsNullOrEmpty(info.AnchorName))
            {
                filter = filter & Filter.Regex(nameof(LiveInfo.AnchorName), info.AnchorName);
            }
            if (!string.IsNullOrEmpty(info.AnchorWechat))
            {
                filter = filter & Filter.Regex(nameof(LiveInfo.AnchorWechat), info.AnchorWechat);
            }
            if (info.LiveSatus.HasValue && info.LiveSatus.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(LiveInfo.LiveSatus), info.LiveSatus);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(LiveInfo.ID));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

    }
}
