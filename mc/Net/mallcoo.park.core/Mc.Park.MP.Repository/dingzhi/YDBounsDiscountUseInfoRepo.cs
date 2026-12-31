using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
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
    public class YDBounsDiscountUseInfoRepo : ParkBaseRepository_Mongo<YDBounsDiscountUseInfo, string>
    {
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        public async Task<List<YDBounsDiscountUseInfo>> GetList(DateTime? startTime, DateTime? endTime, long? mallID, string phone, long? uid, string cyphone, string mcTradeNo, string cyTradeNo, string orderTradeNo, string resultStatue, int? status, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status);
            var list = await GetListAsync(filter, null, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(DateTime? startTime, DateTime? endTime, long? mallID, string phone, long? uid, string cyphone, string mcTradeNo, string cyTradeNo, string orderTradeNo, string resultStatue, int? status)
        {
            var filter = GetFilter(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<YDBounsDiscountUseInfo> GetFilter(DateTime? startTime, DateTime? endTime, long ? mallID, string phone, long? uid, string cyphone, string mcTradeNo, string cyTradeNo, string orderTradeNo, string resultStatue, int? status)
        {
            List<FilterDefinition<YDBounsDiscountUseInfo>> filterList = new List<FilterDefinition<YDBounsDiscountUseInfo>>();
          
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID.Value));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= DateTime.Now.Date.AddDays(1)));
            }
            if (!string.IsNullOrWhiteSpace(phone))
            {
                filterList.Add(Filter.Where(x => x.Mobile == phone));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UID == uid.Value));
            }
            if (!string.IsNullOrWhiteSpace(cyphone))
            {
                filterList.Add(Filter.Where(x => x.CYMobile == cyphone));
            }
            if (!string.IsNullOrWhiteSpace(mcTradeNo))
            {
                filterList.Add(Filter.Where(x => x.MCTradeNo == mcTradeNo));
            }
            if (!string.IsNullOrWhiteSpace(cyTradeNo))
            {
                filterList.Add(Filter.Where(x => x.CYNo == cyTradeNo));
            }
            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo == orderTradeNo));
            }
            if (!string.IsNullOrWhiteSpace(resultStatue))
            {
                filterList.Add(Filter.Where(x => x.ExchangeResult == resultStatue));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Where(x => x.Status == status.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<string> Export_Extend(DateTime? startTime, DateTime? endTime, long? mallID, string phone, long? uid, string cyphone, string mcTradeNo, string cyTradeNo, string orderTradeNo, string resultStatue, int? status, long uidd, string userName, string connString = "")
        {
            var filter = GetFilter(startTime, endTime, mallID, phone, uid, cyphone, mcTradeNo, cyTradeNo, orderTradeNo, resultStatue, status);

            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<YDBounsDiscountUseInfo>();
            var task = new OrderExportTask()
            {
                MallID = mallID.HasValue ? mallID.Value : 0,
                UserID = uidd,
                ConnectionString = connString,
                DatabaseName = this.DatabaseName,
                CollectionName = this.CollectionName,
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.ID).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "MCTradeNo","CYNo","MallID","Mobile","UID","CYMobile","CYBonus","Amount","ExchangeTime","ExchangeResult","Status","OrderTradeNo","UsedTime"
                },
                DisplayFieldNames = new List<string>
                {
                    "猫酷订单号","畅由流水号","mallid","商场用户手机号","用户UID","畅由移动手机号","移动积分数","停车优惠金额(分)","兑换时间","兑换结果","状态","核销车场订单号","核销时间"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 100000,
                BusinessName = "YDBounsDiscountUseInfoExport",
            };

            // 扩展项添加
            task.Extensions.Add(new Extension()
            {
                Field = "Status",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  ""},
                    {"1",  "待使用"},
                    {"2",  "已使用"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ExchangeResult",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"01",  "成功"},
                    {"02",  "失败"},
                })
            });

            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }
    }
}
