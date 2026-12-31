using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ExportExcelRepo : MallBase_OPLog_Repository_Mongo<ExportExcel, long>
    {
        public async Task<ExportExcel> Get(long id) {
            var filter = Filter.Eq(x => x.ID, id);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ExportExcel>> GetList(long uid, long? mallid, int? exportexceltype, DateTime? exportintimestart, DateTime? exportintimeend, ExportExcelStatus? exportexcelstatus,long? groupid, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(uid,mallid, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus,groupid);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long uid, long? mallid, int? exportexceltype, DateTime? exportintimestart, DateTime? exportintimeend, ExportExcelStatus? exportexcelstatus, long? groupid)
        {
            var filter = GetFilter(uid,mallid, exportexceltype, exportintimestart, exportintimeend, exportexcelstatus,groupid);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<ExportExcel> GetFilter(long uid,long? mallid, int? exportexceltype, DateTime? exportintimestart, DateTime? exportintimeend, ExportExcelStatus? exportexcelstatus, long? groupid)
        {
            List<FilterDefinition<ExportExcel>> filterList = new List<FilterDefinition<ExportExcel>>();
            filterList.Add(Filter.Eq(x => x.UID, uid));
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (groupid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GroupID, groupid.Value));
            }
            if (exportexceltype.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ExportType, exportexceltype.Value));
            }
            if (exportintimestart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.ExportInTime, exportintimestart.Value));
            }
            if (exportintimeend.HasValue)
            {
                var endtime = exportintimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lt(x => x.ExportInTime, endtime));
            }
            if (exportexcelstatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ExportExcelStatus, exportexcelstatus.Value));
            }
            var filter = Filter.And(filterList);

            return filter;
        }

        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, ExportExcelType exportExcelType= ExportExcelType.SignRecordList)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportExcelType == exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }

        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlotV2(long userId, string queryString, int minute, ExportExcelType exportExcelType = ExportExcelType.PromotionReceiveList)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportType == (int)exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }

        #endregion

    }
}
