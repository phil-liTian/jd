using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 小程序接口执行次数
    /// </summary>
    [DependencyIoc(typeof(LiveInfoAppIdExecuteTimesRepository))]
    public class LiveInfoAppIdExecuteTimesRepository : LiteAppBaseRepository_Mongo<LiveInfoAppIdExecuteTimes, string>
    {
        /// <summary>
        /// 插入或修改
        /// </summary>
        /// <returns></returns>
        public async Task UpdateInfo(LiveInfoAppIdExecuteTimes entity)
        {
            var update = Update.Set(t => t.AppId, entity.AppId)
                .Set(t => t.ExecuteDate, entity.ExecuteDate)
                .Set(t => t.CreateTime, entity.CreateTime)
                .Set(t => t.LastUpdateTime, entity.LastUpdateTime)
                .Set(t => t.ExecuteTimes, entity.ExecuteTimes);
            await FindOneAndUpdateAsync(t => t.AppId == entity.AppId & t.ExecuteDate == entity.ExecuteDate, update, true, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 获取小程序某天对应的执行数据对象
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<LiveInfoAppIdExecuteTimes> GetByAppIdDate(string appId, DateTime date)
        {
            return await base.GetAsync(x => x.AppId == appId && x.ExecuteDate == date);
        }
    }
}
