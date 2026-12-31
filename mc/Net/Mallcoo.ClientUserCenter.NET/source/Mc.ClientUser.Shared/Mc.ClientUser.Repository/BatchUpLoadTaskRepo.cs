using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 批量上传异步任务Task仓储
    /// </summary>
    public class BatchUpLoadTaskRepo : BaseRepository.Mongo.ClientUserBaseRepository_Mongo<BatchUploadTask, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createTimeStart"></param>
        /// <param name="createTimeEnd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BatchUploadTask>> GetList(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd,int businessType, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, createTimeStart, createTimeEnd, businessType);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createTimeStart"></param>
        /// <param name="createTimeEnd"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd,int businessType)
        {
            var filter = GetFilter(mallID, createTimeStart, createTimeEnd, businessType);

            long count = await CountAsync(filter);
            return count;
        }
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createTimeStart"></param>
        /// <param name="createTimeEnd"></param>
        /// <returns></returns>
        private FilterDefinition<BatchUploadTask> GetFilter(long? mallID, DateTime? createTimeStart, DateTime? createTimeEnd,int businessType)
        {
            List<FilterDefinition<BatchUploadTask>> filterList = new List<FilterDefinition<BatchUploadTask>>();
            
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (createTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createTimeStart.Value));
            }
            if (createTimeEnd.HasValue)
            {
                var endtime = createTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }

            if (businessType > 0)
            {
                filterList.Add(Filter.Eq(x => x.BusinessType, businessType));
            }
            var filter = Filter.And(filterList);

            return filter;
        }


        public async Task<List<BatchUploadTask>> GetListAsync(int limit = 10)
        {
            List<int> businessType = new List<int>() { 1,2,3,4};
            foreach (var busType in businessType)
            {

                //存在正在处理中的Task的相同的MallID、BusinessType的任务不执行
                List<long> mallIDList = new List<long>();
                var processingTaskList = await GetListAsync(t => t.BusinessType == busType && t.ProcessState == Enum.BatchUploadProcessState.Processing);
                if (processingTaskList?.Count > 0)
                {
                    mallIDList = processingTaskList.Select(t => t.MallID).ToList();
                }

                var ebTask = await FindOneAndUpdateAsync(t => (t.ProcessState == Enum.BatchUploadProcessState.LineUp) && !mallIDList.Contains(t.MallID) && t.CreateTime < DateTime.Now.AddSeconds(-2) && t.BusinessType == busType, BatchUpLoadTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddSeconds(1))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "系统").Set(t => t.ProcessState, Enum.BatchUploadProcessState.Processing), sortExp: t => t.CreateTime, sortType: SortType.Ascending);

                if (ebTask == null)
                {
                    continue;
                    //return;
                }
            }
                // TODO: 增加异步任务状态筛选
                var filterList = new List<FilterDefinition<BatchUploadTask>>();
            filterList.Add(Filter.Eq(t => t.ProcessState, Enum.BatchUploadProcessState.LineUp));
            filterList.Add(Filter.Ne(t => t.IsLocked, true));
            filterList.Add(Filter.Lt(t => t.CreateTime, DateTime.Now.AddSeconds(-2)));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.CreateTime),
                readPreference: ReadPreference.PrimaryPreferred,
                limit: limit, skip: 0);
            return list;
        }

        public async Task EnqueueFailAsync(List<long> ids) => await EnqueueAsync(ids, false);

        public async Task EnqueueSuccessAsync(List<long> ids) => await EnqueueAsync(ids, true);

        private async Task EnqueueAsync(List<long> ids, bool isLocked)
        {
            // TODO: 增加异步任务状态变更
            await UpdateManyAsync(x => ids.Contains(x.ID), Update
                .Set(x => x.IsLocked, isLocked)
                .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task<BatchUploadTask> DequeueAsync(long id)
        {
            return await FindOneAndUpdateAsync(x => x.ID == id && x.ProcessState == Enum.BatchUploadProcessState.NotProcess, Update
                .Set(x => x.ProcessState, Enum.BatchUploadProcessState.Processing)
                .Inc(x => x.RunNumber, 1)
                .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueFailedAsync(long id, string message)
        {
            await FindOneAndUpdateAsync(t => t.ID == id, Update
                        .Inc(t => t.RunNumber, 1)
                        .Set(t => t.ErrMessage, message)
                        .Set(t => t.ProcessState, Enum.BatchUploadProcessState.Fail)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }

        public async Task UnDequeueAsync(long id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id && t.ProcessState == Enum.BatchUploadProcessState.Processing, Update
                        .Set(t => t.ProcessState, Enum.BatchUploadProcessState.NotProcess)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }
    }
}
