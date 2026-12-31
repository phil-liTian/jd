using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 第三方接口日志
    /// </summary>
    public class ParkExternCallRepo : ExtParkBaseRepository_Backup_Mongo<ParkExternCall, string>
    {
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkExternCall>> GetList(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "", int pageIndex = 0, int pageSize = 10)
        {
            var filter = GetFilter(mallID, startTime, endTime, method, keyword);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取日志列表Count
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, method, keyword);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkExternCall> GetFilter(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "")
        {
            List<FilterDefinition<Entity.ParkExternCall>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkExternCall>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID));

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
            if (!string.IsNullOrEmpty(method))
            {
                filterList.Add(Filter.Where(x => x.Method.Equals(method)));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.Keyword.Contains(keyword)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkExternCall>> RefreshGetList(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "", int pageIndex = 0, int pageSize = 10)
        {
            var filter = RefreshGetFilter(mallID, startTime, endTime, method, keyword);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkExternCall> RefreshGetFilter(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "")
        {
            List<FilterDefinition<Entity.ParkExternCall>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkExternCall>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID));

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
            if (!string.IsNullOrEmpty(method))
            {
                filterList.Add(Filter.Where(x => x.Method.Contains(method)));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.Response.Contains(keyword)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<string> Export_Extend(long mallID, DateTime startTime, DateTime endTime, string method, long userId = -1, string userName = null, string connString = "")
        {
            var filter = GetFilter_Extend(mallID, startTime, endTime, method);
            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<ParkExternCall>();
            var task = new OrderExportTask()
            {
                MallID = mallID,
                UserID = userId,
                ConnectionString = connString,
                DatabaseName = this.DatabaseName,
                CollectionName = nameof(ParkExternCall),
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.CreateTime).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "Method","Memo","Url","RequestType","Header","Request","Response","StartTime","Mills"
                },
                DisplayFieldNames = new List<string>
                {
                    "方法名称","方法描述","请求链接","请求方式","请求头部","请求数据","返回数据","请求时间","请求耗时（毫秒）"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 100000,
                BusinessName = "FuseLogOrderExport"
            };
            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }

        public FilterDefinition<ParkExternCall> GetFilter_Extend(long mallID, DateTime? startTime, DateTime? endTime, string method)
        {
            List<FilterDefinition<Entity.ParkExternCall>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkExternCall>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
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
            if (!string.IsNullOrEmpty(method))
            {
                filterList.Add(Filter.Where(x => x.Method.Equals(method)));
            }


            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
