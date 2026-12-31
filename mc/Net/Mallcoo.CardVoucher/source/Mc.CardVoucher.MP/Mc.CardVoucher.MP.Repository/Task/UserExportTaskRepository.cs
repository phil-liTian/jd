using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    public class UserExportTaskRepository : CardVoucherBaseRepositoryAsync_Mongo<UserExportTask, long>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">一批次获取的数量</param>
        /// <param name="exportTaskType">获取的任务类别</param>
        /// <returns></returns>
        public async Task<List<UserExportTask>> GetWaitList(int limit, ExportTaskType exportTaskType)
        {
            var filter = Filter.Where(x => x.CreateTime >= DateTime.Now.AddDays(-5) && x.Status == Enum.ExportTaskStatus.Queue && x.ExportTaskType == exportTaskType
            && x.ExportTiming <= DateTime.Now);

            return await GetListAsync(filter, limit: limit);
        }

        /// <summary>
        /// 把任务状态改为失败
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Failure(UserExportTask uet)
        {
            var update = Update.Set(nameof(UserExportTask.Status), Enum.ExportTaskStatus.Failure)
                .Set(nameof(UserExportTask.Desc), uet.Desc);
            await UpdateOneAsync(p => p.ID == uet.ID, update: update).ConfigureAwait(false);
        }

        /// <summary>
        /// 把任务状态改为成功
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Success(UserExportTask uet)
        {
            var update = Update
                .Set(nameof(UserExportTask.ExportEndTime), DateTime.Now)
                .Set(nameof(UserExportTask.Status), Enum.ExportTaskStatus.ExportSuccess)
                .Set(nameof(UserExportTask.Desc), uet.Desc)
                .Set(nameof(UserExportTask.DownloadUrl), uet.DownloadUrl);
            await UpdateOneAsync(p => p.ID == uet.ID, update: update).ConfigureAwait(false);
        }

        /// <summary>
        /// 把任务状态改为导出中
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task ExportIn(UserExportTask uet)
        {
            var update = Update
                .Set(nameof(UserExportTask.Status), Enum.ExportTaskStatus.ExportIn)
                .Set(nameof(UserExportTask.ExportInTime), DateTime.Now);
            await FindOneAndUpdateAsync(p => p.ID == uet.ID, update: update).ConfigureAwait(false);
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
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="createTimeBegin">导出时间[开始]</param>
        /// <param name="createTimeEnd">导出时间[结束]</param>
        private FilterDefinition<UserExportTask> GetSelectWhere(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd)
        {
            //var filter = Filter.And(Filter.Eq(nameof(UserExportTask.MallID), uet.MallID), Filter.Eq(nameof(UserExportTask.UID), uet.UID));

            var filter = Filter.Where(x => x.UID == uet.UID);

            #region 集团ID / 商场ID 处理
            if (uet.GroupID > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == 0 && x.GroupID == uet.GroupID));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == uet.MallID));
            }
            #endregion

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

        /// <summary>
        /// 获取指定的下载明细
        /// </summary>
        /// <param name="id">下载任务ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public async Task<UserExportTask> GetByID(long id, long uid)
        {
            return await GetAsync(x => x.ID == id & x.UID == uid);
        }

        /// <summary>
        /// 记录导出数据量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task RecordDataCount(long id, long count)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Count, count);

            await UpdateOneAsync(filter, update);
        }

    }
}
