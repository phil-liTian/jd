using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkMemberRightsRepo : ParkBaseRepository_Mongo<Entity.ParkMemberRight, string>
    {
        public async Task<List<ParkMemberRight>> GetMPRight(long mallId, string plateNo, string mobile, int? status, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetMPFilter(mallId, plateNo, mobile, status, startTime, endTime);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetMPRightCount(long mallId, string plateNo, string mobile, int? status, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10, bool isDel = false)
        {
            var filter = GetMPFilter(mallId, plateNo, mobile, status, startTime, endTime);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<ParkMemberRight> GetMPFilter(long mallId, string plateNo, string mobile, int? status, DateTime? startTime, DateTime? endTime)
        {
            List<FilterDefinition<ParkMemberRight>> filterList = new List<FilterDefinition<ParkMemberRight>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.Status == Enum.Status.Freezed));
            
            if (status.HasValue)
            {
                filterList.Add(Filter.Where(x => x.DeductType == status.Value));
            }
       
            if (!string.IsNullOrEmpty(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1).AddSeconds(-1)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
