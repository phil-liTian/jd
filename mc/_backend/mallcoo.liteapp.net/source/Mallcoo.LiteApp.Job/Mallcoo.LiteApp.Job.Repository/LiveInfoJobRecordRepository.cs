using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 直播组件JOB执行记录
    /// </summary>
    [DependencyIoc(typeof(LiveInfoJobRecordRepository))]
    public class LiveInfoJobRecordRepository : LiteAppBaseRepository_Mongo<LiveInfoJobRecord, long>
    {

        /// <summary>
        /// 获取最新一条JOB执行数据
        /// 原逻辑为查询最新未删除的数据
        /// 此处查询条件并不好，改成查询最新的一条数据，如果isDel=true或者是null，认为需要重新插入数据
        /// </summary>
        /// <returns></returns>
        public async Task<LiveInfoJobRecord> GetLastRecord()
        {
            var record = await base.GetAsync(null, sort: Sort.Descending(nameof(LiveInfoJobRecord.ID)));
            if (record == null || record.IsDel)
            {
                return null;
            }
            return record;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public async Task AddRecord(LiveInfoJobRecord record)
        {
            await base.InsertAsync(record);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRecord(long id, long currentIndex = 0, bool isFinished = false)
        {
            var filter = Filter.Eq(nameof(LiveInfoJobRecord.ID), id);
            UpdateDefinition<LiveInfoJobRecord> update = null;
            if (currentIndex != 0)//完成单个，就修改该值
            {
                update = Update.Set(nameof(LiveInfoJobRecord.CurrentIndex), currentIndex);
            }
            if (isFinished)//完成时候不修改currentIndex
            {
                update = Update.Set(nameof(LiveInfoJobRecord.EndTime), DateTime.Now)
                     .Set(nameof(LiveInfoJobRecord.IsFinished), true);
            };
            await this.UpdateOneAsync(filter, update);
        }
    }
}
