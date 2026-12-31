using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.Sales;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Mc.Mall.Enum;
using Mc.Content.Enum;

/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/20 16:13:04
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Content.ClientApp.Repository
{
    public class SalesDataDailyRepo : ContentBaseRepository_Mongo<SalesDataDaily, string>
    {

        public async Task<List<SalesDataDaily>> GetWhere(long mallId, DateTime startTime, DateTime endTime)
        {
            var filter = new List<FilterDefinition<SalesDataDaily>>();
            filter.Add(Filter.Eq(t => t.MallID, mallId));
            filter.Add(Filter.Gte(t => t.IncomeDate, startTime));
            filter.Add(Filter.Lte(t => t.IncomeDate, endTime));
            return await base.GetListAsync(Filter.And(filter));
        }




        public async Task<SalesDataDaily> Get(long mallID, DateTime incomeDate)
        {
            return await GetAsync(Filter.Where(m => m.MallID == mallID && m.IncomeDate == incomeDate));
        }
        public async Task UpdateData(SalesDataDaily data)
        {
            await FindOneAndUpdateAsync(Filter.Where(m => m.IncomeDate == data.IncomeDate && m.MallID == data.MallID), data, true);
        }


        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public async Task<SalesDataDaily> GetByIncomeDateAsync(long mallId, DateTime incomeDate)
        {
            return await base.GetAsync(Filter.Where(t => t.MallID == mallId && t.IncomeDate == incomeDate));
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(long mallId, DateTime incomeDate, double incomeAmount, int incomeCount, int reportShopCount, bool IsFinished)
        {
            var filter = Filter.Where(t => t.MallID == mallId && t.IncomeDate == incomeDate);

            var update = Builders<SalesDataDaily>.Update
                    .Inc(t => t.IncomeAmount, -incomeAmount)
                    .Inc(t => t.IncomeCount, -incomeCount)
                    .Inc(t => t.ReportShopCount, -reportShopCount)
                    .Set(t => t.IsFinished, IsFinished);

            await FindOneAndUpdateAsync(filter, update);

            return true;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        //public async Task<bool> UpdateAsync(long mallId, DateTime incomeDate, double incomeAmount, int incomeCount,int reportShopCount,bool IsFinished)
        //{
        //    var filter = Filter.Where(t => t.MallID == mallId && t.IncomeDate == incomeDate);

        //    var update = Builders<SalesDataDaily>.Update
        //            .Inc(t => t.IncomeAmount, -incomeAmount)
        //            .Inc(t => t.IncomeCount, -incomeCount)
        //          .Inc(t => t.ReportShopCount, -reportShopCount)
        //          .Set(t => t.IsFinished, IsFinished);

        //    await FindOneAndUpdateAsync(filter, update);

        //    return true;
        //}

        public async Task<List<SalesDataDaily>> GetMonthlyListAsync(long mallID, bool? isFinished = null, DateTime? startTime = null, DateTime? endTime = null)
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

    }


}
