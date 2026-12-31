using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 优惠核心回滚失败
    /// </summary>
    public class ActivityDiscountRefundRecordRepo : MallSPBaseRepository_Mongo<ActivityDiscountRefundRecord, long>
    {
        #region 查询记录

        public async Task<List<ActivityDiscountRefundRecord>> GetList()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.BusiType, 3),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Queue),
                                Filter.Gt(x => x.RetryOverCount,0)
                );
            var projection = Projection.Exclude(x => x.Desc);
            var sort = Sort.Ascending(x => x.ID);
            
            return await base.GetListAsync(filter: filter, projection: projection,sort:sort,limit:20);
        }

        #endregion

        #region 执行
        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActivityDiscountRefundRecord> Execute(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,id),
                                Filter.Eq(x => x.BusiType, 3),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Queue),
                                Filter.Gt(x => x.RetryOverCount, 0)
                );
            var update = Update.Inc(x => x.RetryOverCount, -1)
                               .Set(x => x.Status, Enum.PromotionTaskStatus.Executing)
                               .Set(x => x.ExecuteTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 重试
        public async Task ExecuteRetry(long id,string mess ="重试")
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.BusiType, 3),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Enum.PromotionTaskStatus.Queue)
                               .Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 执行失败
        public async Task ExecuteFail(long id,string mess)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.BusiType, 3),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Enum.PromotionTaskStatus.Failure)
                               .Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 执行成功
        public async Task ExecuteSuccess(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.BusiType, 3),
                                Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Enum.PromotionTaskStatus.Success);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 清理已经成功的记录
        public async Task ClearSuccessData()
        {
            var filter = Filter.Eq(x => x.Status, Enum.PromotionTaskStatus.Success);
            await base.DeleteManyAsync(filter: filter);
        }
        #endregion
    }
}
