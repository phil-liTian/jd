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
    public class SalesDataRepo : ContentBaseRepository_Mongo<SalesData, long>
    {
        public async Task<bool> HasReported(long shopID, long mallID, DateTime incomeDate)
        {
            return (await CountAsync(Filter.Where(m => m.ShopID == shopID && m.MallID == mallID && m.IncomeDate == incomeDate && m.Status == Mall.Enum.Status.Normal))) > 0;
        }

        public async Task<List<SalesData>> HasReportedV2(long shopID, long mallID, DateTime incomeDate)
        {
            return (await GetListAsync(Filter.Where(m => m.ShopID == shopID && m.MallID == mallID && m.IncomeDate == incomeDate && m.Status == Mall.Enum.Status.Normal)));
        }


        public async Task Add(List<SalesData> data)
        {
            await InsertBatchAsync(data);
        }

        public async Task<List<SalesData>> GetSalesDataByDate(GetSalesDataRequest request)
        {
            return await GetListAsync(Filter.Where(m => m.MallID == request.MallID && m.ShopID == request.ShopID && m.IncomeDate == request.IncomeDate && m.Status == Mall.Enum.Status.Normal), Builders<SalesData>.Projection.Expression(m => new SalesData { IncomeAmount = m.IncomeAmount, IncomeCount = m.IncomeCount, CashType = m.CashType, Photos = m.Photos, CashTypeID = m.CashTypeID }));
        }

        public async Task<List<SalesData>> GetSalesDataByDate2(GetSalesDataRequest request)
        {
            return await GetListAsync(Filter.Where(m => m.MallID == request.MallID && m.ShopID == request.ShopID && m.IncomeDate == request.IncomeDate && m.Status == Mall.Enum.Status.Normal), Builders<SalesData>.Projection.Expression(m =>
            new SalesData
            {
                ID = m.ID,
                IncomeAmount = m.IncomeAmount,
                IncomeCount = m.IncomeCount,
                CashType = m.CashType,
                Photos = m.Photos,
                CashTypeID = m.CashTypeID,
                ApproveStatus = m.ApproveStatus,
                Reason = m.Reason,
                Remark =m.Remark,
                BusinessStartTime = m.BusinessStartTime,
                BusinessEndTime = m.BusinessEndTime
            }));
        }

        public async Task<List<BsonDocument>> GetReportedStatus(GetReportedStatusRequest request)
        {
            //            var filter = Filter.Where(m => m.MallID == request.MallID && m.ShopID == request.ShopID && m.IncomeDate >= DateTime.Parse(request.StartDate + "-01") && m.IncomeDate < DateTime.Parse(request.EndDate + "-01").AddMonths(1));
            //            return await GetCollection().Aggregate().Match(filter).Group(new BsonDocument { { "_id", new BsonDocument { { "year", new BsonDocument("$year", "$IncomeDate") }, { "month", new BsonDocument("$month", "$IncomeDate") }, { "day", new BsonDocument("$dayOfMonth", "$IncomeDate") } } } , { "count", new BsonDocument("$sum", 1) }
            //}).Sort(new BsonDocument{ { "_id.year", 1 }, { "_id.month", 1 }, { "_id.day", 1 } }).ToListAsync();
            var filter = Filter.Where(m => m.MallID == request.MallID && m.Status == Mall.Enum.Status.Normal && m.ShopID == request.ShopID && m.IncomeDate >= DateTime.Parse(request.StartDate + "-01") && m.IncomeDate < DateTime.Parse(request.EndDate + "-01").AddMonths(1));
            return await GetCollection().Aggregate().Match(filter).Group(new BsonDocument { { "_id", new BsonDocument { { "year", new BsonDocument("$year", "$IncomeDate") }, { "month", new BsonDocument("$month", "$IncomeDate") }, { "day", new BsonDocument("$dayOfMonth", "$IncomeDate") } } } }).Project(new BsonDocument { { "year", "$_id.year" }, { "month", "$_id.month" }, { "day", "$_id.day" }, { "_id", 0 } }).ToListAsync();
        }


        public List<SalesData> GetDaySalesDataPage(DateTime startTime, DateTime endTime, long mallId, int? approveStatus, int pageIndex = 1, int pageSize = 10, string shopName = "",List<long> shopIDList=null)
        {

            var pipeline = new List<BsonDocument>();
             pipeline.Add(new BsonDocument("$match", new BsonDocument("MallID", mallId)));
            pipeline.Add(new BsonDocument("$match", new BsonDocument("Status", Status.Normal)));
            //pipeline.Add(new BsonDocument("$match", new BsonDocument("ShopName", "/米/")));  approveStatus


            if (approveStatus.HasValue)
            {
                pipeline.Add(new BsonDocument("$match", new BsonDocument("ApproveStatus", approveStatus)));
            }
            if (shopIDList!=null) {
                pipeline.Add(new BsonDocument("$match", new BsonDocument("ShopID", new BsonDocument("$in", BsonValue.Create(shopIDList)))));
            }

            pipeline.Add(new BsonDocument("$match", new BsonDocument("ShopName", new BsonDocument { { "$regex", ".*"+shopName } })));

            pipeline.Add(new BsonDocument("$match", new BsonDocument("IncomeDate", new BsonDocument { { "$gte", startTime },{ "$lt", endTime } })));

            pipeline.Add(new BsonDocument("$group", new BsonDocument {
                      { "_id", new BsonDocument { { "ShopID", "$ShopID" } } },
                      { "ShopName", new BsonDocument { { "$first", "$ShopName" } } },
                      { "IncomeDate", new BsonDocument { { "$first", "$IncomeDate" }} },
                      { "ApproveStatus",new BsonDocument("$first","$ApproveStatus")}
            }));

            pipeline.Add(new BsonDocument("$project", new BsonDocument {
                        { "_id", 0 }, { "ShopID", "$_id.ShopID" }, { "ShopName", "$ShopName" },{ "ApproveStatus", "$ApproveStatus" }, { "IncomeDate","$IncomeDate"}
            }));

            int n = (pageIndex - 1) * pageSize;
            pipeline.Add(new BsonDocument("$skip", n));  //(pageIndex - 1) * pageSize
            pipeline.Add(new BsonDocument("$limit", pageSize));//pageSize
            pipeline.Add(new BsonDocument("$sort", new BsonDocument { { "IncomeDate", 1 } }));
            try
            {
                var finishedShopList = base.GetCollection().Aggregate<SalesData>(pipeline.ToArray()).ToList();

                return finishedShopList;
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }




        public async Task<List<SalesData>> GetDaySalesData(DateTime startTime, DateTime endTime, long mallId, int? approveStatus, long shopId = -999, int pageIndex = -1, int pageSize = -1, string shopName = "")
        {
            var filter = new List<FilterDefinition<SalesData>>();
         
            filter = GetWhere( startTime,  endTime,  mallId, approveStatus,  shopId ,  shopName);
            var sort = Sort.Descending(t => t.IncomeDate);
            if (pageIndex > 0 && pageSize > 0)
            {
                return await GetListAsync(Filter.And(filter), limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);
            }
            else
            {
                return await GetListAsync(Filter.And(filter), sort: sort);
            }

        }

        public async Task<long> GetDaySalesDataCount(DateTime startTime, DateTime endTime, long mallId, int? approveStatus, long shopId = -999, string shopName = "")
        {
            var filter = new List<FilterDefinition<SalesData>>();
            filter = GetWhere(startTime, endTime, mallId, approveStatus, shopId, shopName);
            return await CountAsync(Filter.And(filter));
        }


        public List<FilterDefinition<SalesData>> GetWhere(DateTime startTime, DateTime endTime, long mallId, int? approveStatus, long shopId = -999, string shopName = "")
        {

            var filter = new List<FilterDefinition<SalesData>>();
            filter.Add(Filter.Eq(t => t.MallID, mallId));
            filter.Add(Filter.Gte(t => t.IncomeDate, startTime));
            filter.Add(Filter.Lte(t => t.IncomeDate, endTime));
            filter.Add(Filter.Eq(t => t.Status, Status.Normal));
            if (shopId > 0)
            {
                filter.Add(Filter.Eq(t => t.ShopID, shopId));
            }
            if (approveStatus.HasValue)
            {
                filter.Add(Filter.Eq(t => t.ApproveStatus, (ApproveStatus)approveStatus));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                //filter.Add(Filter.Regex(t=>t.ShopName, new BsonRegularExpression(new System.Text.RegularExpressions.Regex("1", System.Text.RegularExpressions.RegexOptions.IgnoreCase))));
                filter.Add(Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            return filter;
        }





        public async Task<List<SalesData>> GetDaySalesDataArr(DateTime startTime, DateTime endTime, long mallId, int? NoapproveStatus, long shopId = -999)
        {
            var filter = new List<FilterDefinition<SalesData>>();
            filter.Add(Filter.Eq(t => t.MallID, mallId));
            filter.Add(Filter.Gte(t => t.IncomeDate, startTime));
            filter.Add(Filter.Lte(t => t.IncomeDate, endTime));
            filter.Add(Filter.Eq(t => t.Status, Status.Normal));
            if (shopId > 0)
            {
                filter.Add(Filter.Eq(t => t.ShopID, shopId));
            }
            if (NoapproveStatus.HasValue)
            {
                filter.Add(Filter.Where(x => x.ApproveStatus != (ApproveStatus)NoapproveStatus));
            }

            var sort = Sort.Descending(t => t.IncomeDate);

            return await GetListAsync(Filter.And(filter), sort: sort);
        }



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
        /// 删除(商户某一天上报的数据)
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task DeleteAsync(long shopId, DateTime incomeDate)
        {
            var now = DateTime.Now;
            await UpdateManyAsync(t => t.ShopID == shopId && t.IncomeDate == incomeDate && t.Status != Status.Deleted,
                Builders<SalesData>.Update.Set(t => t.Status, Status.Deleted).Set(x=>x.UpdateTime, now));
        }






        /// <summary>
        /// 审核(商户某一天上报的数据)
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        public async Task ApproveAsync(long mallId, long shopId, DateTime incomeDate, ApproveStatus status, string reason, long approverID, string approver)
        {
            var now = DateTime.Now;
            var query = Builders<SalesData>.Filter.Where(t => t.ShopID == shopId && t.IncomeDate == incomeDate && t.MallID == mallId);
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
        /// 获取已上报商户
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




    }
}
