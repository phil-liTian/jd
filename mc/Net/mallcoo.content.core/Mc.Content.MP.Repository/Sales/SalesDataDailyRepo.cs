using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Sales
{
    public class SalesDataDailyRepo : ContentBaseRepository_Mongo<SalesDataDaily, string>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<SalesDataDaily>> GetListAsync(long mallID, bool? isFinished = null, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, isFinished, startTime, endTime);
            var sort = Sort.Descending(t => t.IncomeDate);

            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return result;
        }

        public async Task<List<SalesDataDaily>> GetMonthlyListAsync(long mallID, bool? isFinished = null, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var pipeline = new List<BsonDocument>();
            pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallID)));
            if (isFinished.HasValue)
                pipeline.Add(new BsonDocument("$match", new BsonDocument("IsFinished", isFinished.Value)));
            if (startTime.HasValue)
                pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", new BsonDocument("$gte", startTime.Value))));
            if (endTime.HasValue)
                pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", new BsonDocument("$lt", DateTime.Parse(endTime.Value.ToString("yyyy-MM")).AddMonths(1)))));

            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "IncomeYear", "$IncomeYear" }, { "IncomeMonth", "$IncomeMonth"} } },
                      { "IncomeAmount", new BsonDocument("$sum", "$IncomeAmount") },
                      { "IncomeCount", new BsonDocument("$sum", "$IncomeCount") },
                      { "IncomeDate",new BsonDocument("$first","$IncomeDate")},
                      { "IsFinished",new BsonDocument("$first","$IsFinished")}
            }));

            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "IncomeYear", "$_id.IncomeYear" }, { "IncomeMonth","$_id.IncomeMonth"},
                      { "IncomeAmount", "$IncomeAmount" },{ "IncomeCount", "$IncomeCount" },
                      { "IncomeDate","$IncomeDate"},{ "IsFinished","$IsFinished"}
            }));

            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "IncomeYear", -1 }, { "IncomeMonth", -1 } }));

            var list = await base.GetCollection().Aggregate<SalesDataDaily>(pipeline.ToArray()).ToListAsync();
            return list;
        }

        /// <summary>
        /// 判断当月是否已经上报
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<bool> HasUnFinishedMonthly(long mallID, DateTime startTime, DateTime endTime)
        {
            long count = await CountAsync(o => o.MallID == mallID && o.IncomeDate >= startTime && o.IncomeDate <= endTime);
            if (count < endTime.Day)
            {
                return true;
            }
            else
            { 
                bool hasUnFinished=await ExistsAsync(o=>o.MallID==mallID && o.IncomeDate>=startTime && o.IncomeDate<=endTime && o.IsFinished==false);
                return hasUnFinished;
            }
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsync(long mallID, bool? isFinished = null, DateTime? startTime = null, DateTime? endTime = null)
        {
            var filter = GetFilter(mallID, isFinished, startTime, endTime);

            var count = await CountAsync(filter);

            return count;
        }


        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public async Task<SalesDataDaily> GetByIncomeDateAsync(long mallId,DateTime incomeDate)
        {
            return await base.GetAsync(Filter.Where(t =>t.MallID==mallId && t.IncomeDate==incomeDate));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(SalesDataDaily model)
        {
            await base.InsertAsync(model);

            return true;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(long mallId,DateTime incomeDate, double incomeAmount, int incomeCount, int reportShopCount, bool IsFinished)
        {
            var filter = Filter.Where(t =>t.MallID==mallId && t.IncomeDate==incomeDate);

            var now = DateTime.Now;
            var update = Builders<SalesDataDaily>.Update
                    .Inc(t => t.IncomeAmount, -incomeAmount)
                    .Inc(t => t.IncomeCount, -incomeCount)
                    .Inc(t => t.ReportShopCount, -reportShopCount)
                    .Set(t => t.UpdateTime, now)
                    .Set(t => t.IsFinished, IsFinished);

            await FindOneAndUpdateAsync(filter, update);

            return true;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateApproveAsync(long mallId, DateTime incomeDate, bool IsFinished)
        {
            var filter = Filter.Where(t => t.MallID == mallId && t.IncomeDate == incomeDate);

            var update = Builders<SalesDataDaily>.Update
                    .Set(t => t.IsFinished, IsFinished);

            await FindOneAndUpdateAsync(filter, update);

            return true;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ReCountAsync(long mallId, DateTime incomeDate, double incomeAmount, int incomeCount, int reportShopCount, bool IsFinished)
        {
            var now = DateTime.Now;

            var filter = Filter.Where(t => t.MallID == mallId && t.IncomeDate == incomeDate);

            var update = Builders<SalesDataDaily>.Update
                    .Set(t => t.IncomeAmount, incomeAmount)
                    .Set(t => t.IncomeCount, incomeCount)
                    .Set(t => t.ReportShopCount, reportShopCount)
                    .Set(t => t.IsFinished, IsFinished)
                    .Set(t =>t.UpdateTime,now);

            await FindOneAndUpdateAsync(filter, update);

            return true;
        }



        #region helpers
        /// <summary>
        /// 根据参数组合查询条件
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="userName">用户名</param>
        /// <param name="type">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="articleId">文章编号</param>
        private FilterDefinition<SalesDataDaily> GetFilter(long mallID, bool? isFinished, DateTime? startTime, DateTime? endTime)
        {
            var filter = new List<FilterDefinition<SalesDataDaily>>() { Filter.Eq(t => t.MallID, mallID), Filter.Gt(t => t.IncomeCount,0) };

            if (isFinished.HasValue)
            {
                filter.Add(Filter.Eq(t => t.IsFinished, isFinished.Value));
            }

            if (startTime.HasValue)
            {
                filter.Add(Filter.Gte(t => t.IncomeDate, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter.Add(Filter.Lt(t => t.IncomeDate, endTime.Value.AddDays(1)));
            }

            return Filter.And(filter);
        }
        #endregion

    }

}
