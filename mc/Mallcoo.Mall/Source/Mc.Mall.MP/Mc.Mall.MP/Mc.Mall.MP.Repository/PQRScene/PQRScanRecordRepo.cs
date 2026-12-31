using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;
using MongoDB.Bson;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 投放点变更记录仓储
    /// </summary>
    public class PQRScanRecordRepo : MallSPBaseRepository_Mongo<PQRScanRecord, string>
    {
        public async Task<List<PQRScanRecord>> GetList(long mallID, DateTime? startTime, DateTime? endTime, string scene, string location,int? qrCodeType, PQRBusinessType? businessType,int? statisticType, int pageIndex = 1, int pageSize = 10, string id = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, scene, location, qrCodeType, businessType, statisticType, id);

            return await GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), pageSize, (pageIndex - 1) * pageSize);
        }

        public async Task<long> GetCount(long mallID, DateTime? startTime, DateTime? endTime, string scene, string location,int? qrCodeType, PQRBusinessType? businessType, int? statisticType, int pageIndex = 1, int pageSize = 10, string id = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, scene, location, qrCodeType, businessType, statisticType, id);

            var count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<PQRScanRecord> GetFilter(long mallID, DateTime? startTime, DateTime? endTime, string scene, string location, int? qrCodeType,PQRBusinessType? businessType, int? statisticType, string id = "")
        {
            var filter = new List<FilterDefinition<PQRScanRecord>>() { Filter.Eq(t => t.MallID, mallID) };
            if (startTime.HasValue)
            {
                filter.Add(Filter.Gte(t => t.CreateTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                // filter.Add(Filter.Lte(t => t.CreateTime, endTime.Value.AddDays(1).AddSeconds(-1)));
                filter.Add(Filter.Lte(t => t.CreateTime, endTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(scene))
            {
                filter.Add(Filter.Where(t => t.Scene == scene));
            }
            if (!string.IsNullOrWhiteSpace(location))
            {
                filter.Add(Filter.Where(t => t.Location == location));
            }
            if (qrCodeType.HasValue)
            {
                var filter1 =qrCodeType==0? Filter.Eq(t => t.QrCodeType, qrCodeType.Value) | Filter.Exists(t => t.QrCodeType, false): Filter.Eq(t => t.QrCodeType, qrCodeType.Value);
                filter.Add(filter1);
            }
            if (businessType.HasValue)
            {
                filter.Add(Filter.Eq(t => t.BusinessType, businessType.Value));
            }
            if (statisticType.HasValue)
            {
                filter.Add(Filter.Eq(t => t.StatisticType, statisticType.Value));
            }
            if (!string.IsNullOrEmpty(id))
            {
                filter.Add(Filter.Lt(x => x.ID, id));
            }
            return Filter.And(filter);
        }
    }
}
