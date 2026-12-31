using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 直播信息数据
    /// </summary>
    [DependencyIoc(typeof(LiveInfoRepository))]
    public class LiveInfoRepository : LiteAppBaseRepository_Mongo<LiveInfo, long>
    {
        /// <summary>
        /// 插入直播信息
        /// </summary>
        /// <returns></returns>
        public async Task AddLiveInfo(LiveInfo entity)
        {
            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 修改直播信息
        /// </summary>
        /// <returns></returns>
        public async Task UpdateLiveInfo(LiveInfo entity)
        {
            var filter = Filter.Eq(nameof(LiveInfo.ID), entity.ID);
            var update = Update.Set(nameof(LiveInfo.RoomName), entity.RoomName)
                .Set(nameof(LiveInfo.StartTime), entity.StartTime)
                .Set(nameof(LiveInfo.EndTime), entity.EndTime)
                .Set(nameof(LiveInfo.LiveSatus), entity.LiveSatus)
                .Set(nameof(LiveInfo.CoverImg), entity.CoverImg)
                .Set(nameof(LiveInfo.Goods), entity.Goods)
                .Set(nameof(LiveInfo.Order), entity.Order)
                .Set(nameof(LiveInfo.AnchorName), entity.AnchorName)
                .Set(nameof(LiveInfo.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        public async Task UpdateMcGoods(LiveInfo entity)
        {
            var filter = Filter.Eq(nameof(LiveInfo.ID), entity.ID);
            var update = Update.Set(nameof(LiveInfo.McGoods), entity.McGoods)
                .Set(nameof(LiveInfo.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取小程序的直播房间数据列表
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<LiveInfo>> GetAppLiveInfo(string appId)
        {
            return await base.GetListAsync(x => x.IsDel == false && x.AppId == appId);
        }

        /// <summary>
        /// 获取小程序及房间号的直播房间数据
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roomId"></param>
        /// <returns></returns>
        public async Task<LiveInfo> GetAppRoomLiveInfo(string appId, long roomId)
        {
            var list =  await base.GetListAsync(x => x.IsDel == false && x.AppId == appId && x.RoomId == roomId);
            if (list != null && list.Count > 0) return list.First();
            return null;
        }

        /// <summary>
        /// 更新回放视频数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateLiveReplay(LiveInfo entity)
        {
            var filter = Filter.Eq(nameof(LiveInfo.ID), entity.ID);
            var update = Update.Set(nameof(LiveInfo.LiveReplay), entity.LiveReplay)
                 .Set(nameof(LiveInfo.IsExistReplay), true)
                .Set(nameof(LiveInfo.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 修改 数据为已经删除
        /// </summary>
        /// <returns></returns>
        public async Task UpdateIsDelBatch(List<long> ids)
        {
            var filter = Filter.In(nameof(LiveInfo.ID), ids);
            var update = Update.Set(nameof(LiveInfo.IsDel), true)
                .Set(nameof(LiveInfo.LastUpdateTime), DateTime.Now);
            await this.UpdateManyAsync(filter, update);
        }
    }
}
