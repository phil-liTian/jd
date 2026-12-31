using MongoDB.Driver;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class XHJBlankRecordRepo : ParkBase_OPLog_Repository_Mongo<XHJBlankRecord, string>
    {
        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<XHJBlankRecord>> GetList(long mallID, long parkID, string mobile, int dataType, int pageIndex = 0, int pageSize = 10)
        {
            var filter = GetFilter(mallID, parkID, mobile, dataType);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取日志列表Count
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, long parkID, string mobile, int dataType)
        {
            var filter = GetFilter(mallID, parkID, mobile, dataType);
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
        public FilterDefinition<XHJBlankRecord> GetFilter(long mallID, long parkID, string mobile, int dataType)
        {
            List<FilterDefinition<XHJBlankRecord>> filterList = new List<FilterDefinition<XHJBlankRecord>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.RecordType == dataType && x.Status == Enum.Status.Normal));

            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task UpdateModelAsync(string id, XHJBlankRecord entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await this.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
