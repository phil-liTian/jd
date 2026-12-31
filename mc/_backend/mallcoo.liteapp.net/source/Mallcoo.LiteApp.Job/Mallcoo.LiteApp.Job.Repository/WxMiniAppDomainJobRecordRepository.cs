using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 小程序通用域名JOB执行记录
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppDomainJobRecordRepository))]
    public class WxMiniAppDomainJobRecordRepository : LiteAppBaseRepository_Mongo<WxMiniAppDomainJobRecord, long>
    {

        /// <summary>
        /// 获取最新一条JOB执行数据
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniAppDomainJobRecord> GetLastRecord()
        {
            var filter = Filter.Eq(nameof(WxMiniAppDomainJobRecord.IsDel), false);
            return await base.GetAsync(filter: filter, sort: Sort.Descending(nameof(WxMiniAppDomainJobRecord.ID)));
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public async Task AddRecord(WxMiniAppDomainJobRecord record)
        {
             await base.InsertAsync(record);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRecord(long id, long currentIndex = 0, bool isFinished = false)
        {
            var filter = Filter.Eq(nameof(WxMiniAppDomainJobRecord.ID), id);
            UpdateDefinition<WxMiniAppDomainJobRecord> update = null;
            if(currentIndex != 0)//完成单个，就修改该值
            {
                update = Update.Set(nameof(WxMiniAppDomainJobRecord.CurrentIndex), currentIndex);
            }
            if(isFinished)//完成时候不修改currentIndex
            {
                update = Update.Set(nameof(WxMiniAppDomainJobRecord.EndTime), DateTime.Now)
                     .Set(nameof(WxMiniAppDomainJobRecord.IsFinished), true);
            };
            await this.UpdateOneAsync(filter, update);
        }
    }
}
