using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job.Repository
{

    [DependencyIoc(typeof(UserExportTaskRepository))]
    public class UserExportTaskRepository : CatCouponBaseRepositoryAsync_Mongo<UserExportTask, long>
    {
        /// <summary>
        /// 获取导出任务中所有不重复的MallID
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMallID()
        {
            return await base.DistinctAsync<long>(x => x.MallID, null);
        }


        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="conditions">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, Enum.ExportTaskType exportTaskType)
        {
            var list = await base.GetListAsync(x => x.UID == userId && x.ExportTaskType == exportTaskType && x.QueryString == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.Status != Enum.ExportTaskStatus.Failure);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        #endregion

        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="uet">导出</param>
        /// <param name="createTimeBegin">导出时间[开始]</param>
        /// <param name="createTimeEnd">导出时间[开始]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<UserExportTask>, long>> GetPageList(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            //取得查询条件
            var filter = GetSelectWhere(uet, createTimeBegin, createTimeEnd);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Descending(p => p.ID), skip: skip);

            return new Tuple<List<UserExportTask>, long>(dataList, count);
        }
        #endregion

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="cvr">卡券规则信息实体</param>
        /// <param name="createTimeBegin">导出时间[开始]</param>
        /// <param name="createTimeEnd">导出时间[结束]</param>
        private FilterDefinition<UserExportTask> GetSelectWhere(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd)
        {
            var filter = Filter.And(Filter.Eq(nameof(UserExportTask.MallID), uet.MallID), Filter.Eq(nameof(UserExportTask.UID), uet.UID));

            if (uet.ExportTaskType > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(UserExportTask.ExportTaskType), uet.ExportTaskType));
            }
            if (uet.Status > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(UserExportTask.Status), uet.Status));
            }

            if (createTimeBegin.HasValue && createTimeBegin.Value > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Gte(nameof(UserExportTask.ExportInTime), createTimeBegin.Value));
            }

            if (createTimeEnd.HasValue && createTimeEnd.Value > DateTime.MinValue)
            {
                filter = Filter.And(filter, Filter.Lte(nameof(UserExportTask.ExportInTime), createTimeEnd.Value));
            }

            return filter;
        }

    }
}
