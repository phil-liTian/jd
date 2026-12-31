using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.ViewModel.Sales;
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
    public class SalesDataRepo : ContentBaseRepository_Mongo<SalesData, long>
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
        public async Task<IEnumerable<SalesData>> GetListAsync(long mallID, long? shopID = null, DateTime? startTime = null, DateTime? endTime = null, ApproveStatus? status = null, List<long> shopIDList = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, shopID, status,startTime, endTime,0, shopIDList);
            var sort = Sort.Descending(t => t.IncomeDate).Descending(t=>t.ID);

            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="incomeStartTime"></param>
        /// <param name="incomeEndTime"></param>
        /// <param name="status"></param>
        /// <param name="shopIDList"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SalesData>,long>> GetListV2Async(long mallID, long? shopID = null, DateTime? createStartTime = null, DateTime? createEndTime =null, DateTime? incomeStartTime =null, DateTime? incomeEndTime =null, ApproveStatus? status = null, List<long> shopIDList = null,long? cashTypeID = null ,long? sortType = null, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<SalesData>>() { Filter.Eq(t => t.MallID, mallID), Filter.Eq(t => t.Status, Status.Normal) };

            if (shopID.HasValue) {
                filterList.Add(Filter.Eq(t => t.ShopID, shopID.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.ApproveStatus, status.Value));
            }
            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.CreateTime, createEndTime.Value.AddDays(1).AddMilliseconds(-1)));
            }
            if (incomeStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.IncomeDate, incomeStartTime.Value));
            }
            if (incomeEndTime.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.IncomeDate, incomeEndTime.Value.AddDays(1).AddMilliseconds(-1)));
            }
            if (shopIDList != null)
            {
                filterList.Add(Filter.Where(x => shopIDList.Contains(x.ShopID)));
            }
            if (cashTypeID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CashTypeID, cashTypeID.Value));
            }

            var filter = Filter.And(filterList);
            SortDefinition<SalesData> sort = null;
            if (sortType.HasValue)
            {
                switch (sortType.Value)
                {
                    case 1://按上报时间
                        sort = Sort.Descending(t => t.CreateTime).Descending(t => t.ID);
                        break;
                    case 2://按交易日期
                        sort = Sort.Descending(t => t.IncomeDate).Descending(t => t.ID);
                        break;
                    case 3://按商户名称
                        sort = Sort.Descending(t => t.ShopName).Descending(t => t.ID);
                        break;
                }
            }
            else {
                sort = Sort.Descending(t => t.IncomeDate).Descending(t => t.ID);
            }

            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);
            var count = await CountAsync(filter);

            return new Tuple<List<SalesData>, long>(result,count);
        }


        public async Task<List<SalesData>> GetListByIdList(long mallID,long shopID,List<long> idList)
        {
            var filterList = new List<FilterDefinition<SalesData>>() { Filter.In(x => x.ID,idList), Filter.Eq(t => t.MallID, mallID), Filter.Eq(t => t.ShopID, shopID), Filter.Eq(t => t.Status, Status.Normal) };
            var filter = Filter.And(filterList);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取商户上报已通过数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SalesData>> GetReportedShop(long mallID, DateTime? startTime, DateTime? endTime)
        {
            var filter = Filter.Where(t => t.MallID == mallID && t.Status == Status.Normal && t.ApproveStatus == ApproveStatus.Approved);

            if (startTime.HasValue) {
                filter = Filter.And(filter, Filter.Where(t=>t.IncomeDate >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(t => t.IncomeDate <= endTime.Value.AddDays(1).AddMilliseconds(-1)));
            }

            var sort = Sort.Descending(t => t.IncomeDate).Descending(t => t.ID);

            var result = await GetListAsync(filter, sort: sort);

            return result;
        }

        public async Task<List<SalesData>> GetReportedShopByIncomeDate(long mallID,long? shopID, DateTime? startTime, DateTime? endTime, List<long> shopIDList = null)
        {
            var filter = Filter.Where(t => t.MallID == mallID && t.Status == Status.Normal && t.ApproveStatus == ApproveStatus.Approved);

            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(t => t.IncomeDate >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(t => t.IncomeDate <= endTime.Value.AddDays(1).AddMilliseconds(-1)));
            }
            if (shopID.HasValue) {
                filter = Filter.And(filter, Filter.Where(t => t.ShopID == shopID));
            }
            if (shopIDList != null)
            {
                filter = Filter.And(filter, Filter.Where(x => shopIDList.Contains(x.ShopID)));
            }

            var sort = Sort.Descending(t => t.IncomeDate).Descending(t => t.ID);

            var result = await GetListAsync(filter, sort: sort);

            return result;
        }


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
        public async Task<List<SalesData>> GetListExportAsync(long mallID, long? shopID = null, DateTime? startTime = null, DateTime? endTime = null, int pageSize = 10, long? id = 0, ApproveStatus? status = null)
        {
            FilterDefinition<SalesData> filter;
            if (id.HasValue && id.Value > 0)
            {
                filter = GetFilter(mallID, shopID:shopID, startTime: startTime, endTime: endTime, id:id.Value, status: status);
            }
            else
            {
                filter = GetFilter(mallID, shopID, startTime: startTime, endTime: endTime, status: status);
            }

            var sort = Sort.Descending(t => t.IncomeDate);

            var result = await GetListAsync(filter, limit: pageSize, sort: sort);

            return result;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsync(long mallID, long? shopID = null, DateTime? startTime = null, DateTime? endTime = null, ApproveStatus? status = null, List<long> shopIDList = null)
        {
            var filter = GetFilter(mallID, shopID, status,startTime, endTime,0, shopIDList);

            var count = await CountAsync(filter);

            return count;
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public async Task<SalesData> GetAsync(long sdid)
        {
            return await base.GetAsync(Filter.Where(o => o.ID == sdid && o.Status == Status.Normal));

        }

        public async Task<SalesData> GetModel( long mallId,long sdid)
        {
            return await base.GetAsync(Filter.Where(o => o.ID == sdid && o.MallID ==mallId && o.Status == Status.Normal));

        }

        /// <summary>
        /// 获取同一商户是否存在其他数据记录
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(long shopId, DateTime incomeDate)
        {
            return await base.ExistsAsync(Filter.Where(o => o.ShopID == shopId && o.IncomeDate == incomeDate && o.Status == Status.Normal));

        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertAsync(SalesData model)
        {
            await base.InsertAsync(model);

            return model.ID > 0 ? true : false;
        }



        /// <summary>
        /// 删除(商户某一天上报的数据)
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task DeleteAsync(long shopId, DateTime incomeDate)
        {
            var now = DateTime.Now;
            await UpdateManyAsync(t => t.ShopID == shopId && t.IncomeDate == incomeDate,
                Builders<SalesData>.Update.Set(t => t.Status, Status.Deleted).Set(x=>x.UpdateTime,now));
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task DeleteAsync(long sdid)
        {
            var now = DateTime.Now;

            await FindOneAndUpdateAsync(t => t.ID == sdid,
                Builders<SalesData>.Update.Set(t => t.Status, Status.Deleted).Set(t=>t.UpdateTime, now));
        }

        /// <summary>
        /// 审核(商户某一天上报的数据)
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task ApproveAsync(long shopId, DateTime incomeDate, ApproveStatus status, string reason,long approverID,string approver)
        {
            var now = DateTime.Now;
            var query = Builders<SalesData>.Filter.Where(t => t.ShopID == shopId && t.IncomeDate == incomeDate);
            var update = Builders<SalesData>.Update
                .Set(t => t.ApproveStatus, status)
                .Set(t => t.ApproveTime, now)
                .Set(t => t.ApproverID, approverID)
                .Set(t => t.Approver, approver)
                .Set(t => t.UpdateTime, now)
                .Set(t => t.Reason, reason);

            await UpdateManyAsync(query, update);

        }


        /// <summary>
        /// 获取已上报商户(审核通过)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        public IEnumerable<SalesData> GetFinishedShopList(long mallID, DateTime incomeDate)
        {
            var pipeline = new List<BsonDocument>();

            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", DateTime.Parse(incomeDate.ToString("yyyy-MM-dd")))));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallID)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("Status", Status.Normal)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("ApproveStatus", ApproveStatus.Approved)));

            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopName", "$ShopName" } } }
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "ShopName", "$_id.ShopName" }
            }));

            //$sort
            //pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "ShopName", 1 }}));

            var finishedShopList = base.GetCollection().Aggregate<SalesData>(pipeline.ToArray()).ToList();

            return finishedShopList;
        }

        /// <summary>
        /// 获取已上报商户(待审核+已通过)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        public long GetReportedShopCount(long mallID, DateTime incomeDate)
        {
            var pipeline = new List<BsonDocument>();

            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", DateTime.Parse(incomeDate.ToString("yyyy-MM-dd")))));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallID)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("Status", Status.Normal)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("ApproveStatus", new BsonDocument("$ne", ApproveStatus.Reject))));

            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopName", "$ShopName" } } }
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "ShopName", "$_id.ShopName" }
            }));

            var finishedShopList = base.GetCollection().Aggregate<SalesData>(pipeline.ToArray()).ToList().Count();

            return finishedShopList;

        }




        /// <summary>
        /// 获取列表（商户数据）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<SalesData> GetListByShop(long mallID, long shopID, DateTime startTime, DateTime endTime)
        {
            var pipeline = new List<BsonDocument>();

            endTime = endTime.AddDays(1);

            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument {
                      { "MallID", mallID },
                      { "ShopID", shopID },
                      { "IncomeDate", new BsonDocument { { "$gte", startTime },{ "$lt", endTime } } },
                      { "Status",  Status.Normal }
            }));

            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "IncomeDate", "$IncomeDate" }} },
                      { "IncomeAmount", new BsonDocument("$sum", "$IncomeAmount") },
                      { "IncomeCount", new BsonDocument("$sum", "$IncomeCount") },
                      { "ApproveStatus",new BsonDocument("$first","$ApproveStatus")}
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "IncomeDate", "$_id.IncomeDate" },{ "IncomeAmount", "$IncomeAmount" },{ "IncomeCount", "$IncomeCount" },{ "ApproveStatus", "$ApproveStatus" }
            }));

            //$sort
            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "IncomeDate", 1 } }));

            var finishedShopList = base.GetCollection().Aggregate<SalesData>(pipeline.ToArray()).ToList();

            return finishedShopList;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<SalesDataDailyCount> GetSumCountListByMall(long mallID,DateTime startTime, DateTime endTime)
        {
            var pipeline = new List<BsonDocument>();

            endTime = endTime.AddDays(1);

            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument {
                      { "MallID", mallID },
                      { "IncomeDate", new BsonDocument { { "$gte", startTime },{ "$lt", endTime } } },
                      { "Status",  Status.Normal },
                      { "ApproveStatus",  new BsonDocument { { "$ne", ApproveStatus.Reject } } }
            }));

            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "IncomeDate", "$IncomeDate" }} },
                      { "IncomeAmount", new BsonDocument("$sum", "$IncomeAmount") },
                      { "IncomeCount", new BsonDocument("$sum", "$IncomeCount") },
                      { "ReportShopCount", new BsonDocument("$sum", 1) }
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "IncomeDate", "$_id.IncomeDate" },{ "IncomeAmount", "$IncomeAmount" },{ "IncomeCount", "$IncomeCount" },{ "ReportShopCount", "$ReportShopCount" }
            }));

            //$sort
            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "IncomeDate", 1 } }));

            var salesDataDailyCountList = base.GetCollection().Aggregate<SalesDataDailyCount>(pipeline.ToArray()).ToList();

            return salesDataDailyCountList;
        }


        /// <summary>
        /// 根据shopId集合 获取列表 一次拉取数据 算未上报日期
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public IEnumerable<SalesData> GetListByShops(long mallID, List<long> shopIDs, DateTime startTime, DateTime endTime)
        {
            var pipeline = new List<BsonDocument>();

            endTime = endTime.AddDays(1);

            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallID)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("ShopID", new BsonDocument("$in", BsonValue.Create(shopIDs)))));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", new BsonDocument("$gte", startTime))));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", new BsonDocument("$lt", endTime))));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("Status", Status.Normal)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("ApproveStatus", new BsonDocument("$ne", ApproveStatus.Reject))));


            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopID", "$ShopID" },{ "IncomeDate", "$IncomeDate" }} },
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "ShopID", "$_id.ShopID" },{ "IncomeDate", "$_id.IncomeDate" }
            }));

            //$sort
            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "IncomeDate", 1 } }));

            var finishedShopList = base.GetCollection().Aggregate<SalesData>(pipeline.ToArray()).ToList();

            return finishedShopList;
        }

        /// <summary>
        /// 根据ShopID和IncomeDate分组 获取当月的商户的数据
        /// </summary>
        /// <returns></returns>
        public List<long> GetShops(long mallID, DateTime startTime, DateTime endTime)
        {
            List<long> shopIds = new List<long>();
            var pipeline = new List<BsonDocument>();


            //$match
            pipeline.Add(new BsonDocument("$match", new BsonDocument {
                { "MallID", mallID },
                { "IncomeDate", new BsonDocument { { "$gte", startTime },{ "$lt", endTime.AddDays(1) } } },
                { "Status", Status.Normal },
                { "ApproveStatus",  new BsonDocument { { "$ne", ApproveStatus.Reject } } }
            }));

            //$group
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopID", "$ShopID" },{ "IncomeDate", "$IncomeDate" }} },
            }));
            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopID", "$_id.ShopID" }} },
                      { "SumDay", new BsonDocument("$sum", 1) },
            }));

            //$project
            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                      { "_id", 0 }, { "ShopID", "$_id.ShopID" },
                { "IncomeDate", "$_id.IncomeDate" },
                { "SumDay","$SumDay"}
            }));

            pipeline.Add(new BsonDocument("$match", new BsonDocument("SumDay", endTime.Day))); //having
            //$sort
            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "ShopID", 1 } }));
            var finishedList = base.GetCollection().Aggregate<BsonDocument>(pipeline.ToArray()).ToList();

            finishedList.ForEach(x => shopIds.Add(Convert.ToInt64(x.GetValue(nameof(SalesData.ShopID)))));

            return shopIds;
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
        private FilterDefinition<SalesData> GetFilter(long mallID, long? shopID = null, ApproveStatus? status = null, DateTime? startTime = null, DateTime? endTime = null, long? id = 0, List<long> shopIDList =null)
        {
            var filter = new List<FilterDefinition<SalesData>>() { Filter.Eq(t => t.MallID, mallID), Filter.Eq(t => t.Status, Status.Normal) };

            if (shopID.HasValue && shopID.Value > 0)
            {
                filter.Add(Filter.Eq(t => t.ShopID, shopID.Value));
            }
            if (status.HasValue)
            {
                filter.Add(Filter.Eq(t => t.ApproveStatus, status.Value));
            }
            if (startTime.HasValue)
            {
                filter.Add(Filter.Gte(t => t.IncomeDate, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter.Add(Filter.Lt(t => t.IncomeDate, endTime.Value.AddDays(1)));
            }
            if (id.HasValue && id > 0)
            {
                filter.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (shopIDList!=null)
            {
                filter.Add(Filter.Where(x => shopIDList.Contains(x.ShopID)));
            }

            return Filter.And(filter);
        }
        #endregion

        public async Task ClearData(long mallId, long shopId, long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.ShopID, shopId)
                );
            await base.FindOneAndDeleteAsync(filter);

        }

    }

}
