using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository.Index
{
    public class MaintenanceHistoryRepo : MallBase_OPLog_Repository_Mongo<MaintenanceHistory, long>
    {
        #region 获取维保历史列表
        /// <summary>
        /// 获取维保历史列表
        /// </summary>
        /// <param name="pageIndex">页数</param>
        /// <param name="status">审核状态</param>
        /// <param name="CreateTime">开始时间</param>
        /// <param name="EndTime">结束时间</param>
        /// <returns></returns>
        /// <returns></returns>
        public async Task<Tuple<List<MaintenanceHistory>, long>> GetList(long? mallId, string status,DateTime? CreateTime,DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (status == "2")
            {
                filter = Filter.And(filter, Filter.Eq(nameof(AuditStatus), AuditStatus.AuditYes));
            }
            else if (status == "3")
            {
                filter = Filter.And(filter, Filter.Eq(nameof(AuditStatus), AuditStatus.AuditNo));
            }
            //else {
            //    filter = Filter.And(filter, Filter.Ne(nameof(AuditStatus), AuditStatus.NotAudit));
            //}
            if (mallId.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MaintenanceHistory.MallID), mallId.Value));
            }

            if (CreateTime.HasValue)
            {
                filter= Filter.And(Filter.Where(x => x.CreateTime >= CreateTime));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(Filter.Where(x => x.EndTime <= EndTime));
            }
            

            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);
            return new Tuple<List<MaintenanceHistory>, long>(dataList, count);
        }
        #endregion


        #region 查询维保历史
        /// <summary>
        /// 查询最新的维保记录
        /// </summary>
        /// <param name="id">维保ID</param>
        /// <returns></returns>
        public async Task<MaintenanceHistory> GetHistoryByMainID(long id)
        {
            var filter = Filter.Eq(nameof(MaintenanceHistory.MaintenanceID), id);
                       //& Filter.Eq(nameof(MaintenanceHistory.OperationType), type);

            var sort = Sort.Descending(nameof(MaintenanceHistory.ID));
            return await base.GetAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 查询维保下所有的历史维保信息
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<MaintenanceHistory>> GetHistoryByMaintenanceIdList(List<long> idList)
        {
            var filter = Filter.In(nameof(MaintenanceHistory.MaintenanceID), idList);
            var sort = Sort.Descending(nameof(MaintenanceHistory.ID));
            return await base.GetListAsync(filter: filter, sort: sort);
        }

        #endregion
    }
}
