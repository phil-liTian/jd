using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ShopReductionFactoryRepo : ParkBaseRepository_Mongo<ShopReduction, long>
    {
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        public async Task<List<ShopReduction>> GetList(long MallID, long ShopID)
        {
            var filter = GetFilter(MallID, ShopID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<ShopReduction> GetFilter(long MallID, long ShopID)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();

            filterList.Add(Filter.Where(x => x.MallID == MallID && x.ShopID == ShopID));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ShopReduction>> GetList(long mallId, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, OperationIdentity operationIdentity, long shopID, string plateNo, string orderTradeNo, string name, List<OperateType> operateTypes, int pageIndex, int pageSize)
        {
            var filter = GetListFilter(mallId, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID, plateNo, orderTradeNo, name, operateTypes);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallId, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, OperationIdentity operationIdentity, long shopID, string plateNo, string orderTradeNo, string name, List<OperateType> operateTypes)
        {
            var filter = GetListFilter(mallId, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID, plateNo, orderTradeNo, name, operateTypes);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ShopReduction> GetListFilter(long mallId, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, OperationIdentity operationIdentity, long shopID, string plateNo, string orderTradeNo, string name, List<OperateType> operateTypes)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId));

            if (shopID > 0)
            {
                filterList.Add(Filter.Where(x => x.ShopID == shopID));
            }

            if (!string.IsNullOrWhiteSpace(fundInOutNo))
            {
                filterList.Add(Filter.Where(x => x.FundInOutNo == fundInOutNo));
            }
            if (operateTimeStart.HasValue)
            {
                filterList.Add(Filter.Where(x => x.OperateTime >= operateTimeStart.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.OperateTime >= DateTime.Now.Date.AddDays(1)));
            }

            if (operateTimeEnd.HasValue)
            {
                filterList.Add(Filter.Where(x => x.OperateTime <= operateTimeEnd.Value.AddDays(1)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.OperateTime <= DateTime.Now.Date.AddDays(1)));
            }
            if (operationIdentity != OperationIdentity.NIL)
            {
                filterList.Add(Filter.Where(x => x.OperationIdentity == operationIdentity));
            }
            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            if (!string.IsNullOrWhiteSpace(name))
            {
                filterList.Add(Filter.Where(x => x.Operator == name));
            }
            if (operateTypes.Count > 0)
            {
                filterList.Add(Filter.Where(x => operateTypes.Contains(x.OperateType)));
            }
            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo == orderTradeNo));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<string> Export_Extend(long mallId, string fundInOutNo, DateTime? operateTimeStart, DateTime? operateTimeEnd, OperationIdentity operationIdentity, long shopID, string plateNo
            , string orderTradeNo, string name, List<OperateType> operateTypes, long uid, string userName, string connString = "")
        {
            var filter = GetListFilter(mallId, fundInOutNo, operateTimeStart, operateTimeEnd, operationIdentity, shopID, plateNo, orderTradeNo, name, operateTypes);

            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<ShopReduction>();
            var task = new OrderExportTask()
            {
                MallID = mallId,
                UserID = uid,
                ConnectionString = connString,
                DatabaseName =this.DatabaseName ,
                CollectionName = this.CollectionName,
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.ID).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "FundInOutNo","OperationIdentity","MallName","ShopName","OperateType","PlateNo","Amount","OrderTradeNo","OperateTime","Operator","Desc"
                },
                DisplayFieldNames = new List<string>
                {
                    "资金增减订单号","操作身份属性","操作身份","操作身份","操作类型","车牌号","金额（分）","停车缴费订单号","操作时间","操作人账号","备注"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 100000,
                BusinessName = "ShopRedutonExport",
            };
            
            // 扩展项添加
            task.Extensions.Add(new Extension()
            {
                Field = "OperationIdentity",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  ""},
                    {"1",  "商户"},
                    {"2",  "商场"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "OperateType",
                FieldDict = (JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1",  "增加额度"},
                    {"2",  "减少额度"},
                    {"3","发放减免"},
                    {"4", "过期退回"},
                    {"5",  "缴费失败退回"}
                }))
            });

            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }
    }
}
