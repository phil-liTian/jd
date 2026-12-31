using Mc.Coupon.Weixin.Entity.Error;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class DownloadTaskRepoAsync : WxCouponBaseRepository_MongoAsync<DownloadDetail, long>
    {
        #region 有关下载状态的查询/操作
        /// <summary>
        /// 查看有多少需要下载的任务
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<long>> GetNeedDownLoadAsync()
        {
            //获取所有待处理或下载失败的  并且尝试下载次数小于3次的
            var filter = Filter.Where(x => (x.TaskStatus == DownloadTaskStatus.Initial || x.TaskStatus == DownloadTaskStatus.DownLoadFaild) && x.TryCount < 3);
            var result = await GetListAsync(filter);
            if (result != null && result.Count > 0)
            {
                return result.Select(x => x.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }
        /// <summary>
        /// 获取一个待处理的下载任务并将其状态更新成正在下载
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<DownloadDetail> GetOneAndUpdateStatus(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            filter = filter & Filter.Where(x => (x.TaskStatus == DownloadTaskStatus.Initial || x.TaskStatus == DownloadTaskStatus.DownLoadFaild) && x.TryCount < 3);
            var update = Update.Set(x => x.TaskStatus, DownloadTaskStatus.Downloading)
                                .Inc(x => x.TryCount, 1);
            return await FindOneAndUpdateAsync(filter, update);
        }
        /// <summary>
        /// 更新下载状态
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateDownloadStatus(long id, DownloadTaskStatus status)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.TaskStatus, status)
                .Set(x => x.DownLoadTime, DateTime.Now);
            await UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 更新数据实体
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateDownloadTask(DownloadDetail entity)
        {
            await UpdateOneAsync(x => x.ID == entity.ID, entity);
        }
        #endregion

        #region 有关数据状态的查询/操作
        /// <summary>
        /// 查看有多少下载完成数据尚未处理的任务
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<long>> GetDownloadedAsync()
        {
            var filter = Filter.Eq(x => x.TaskStatus, DownloadTaskStatus.DownloadSuccess);
            filter = filter & Filter.Eq(x => x.DataStatus, DownloadDataStatus.None);
            var result = await GetListAsync(filter);
            if (result != null && result.Count > 0)
            {
                return result.Select(x => x.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }

        /// <summary>
        /// 获取一个一下载完毕但数据待处理的下载任务并将其数据状态更新成正在处理
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<DownloadDetail> GetOneAndUpdateDataStatus(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            filter = filter & Filter.Eq(x => x.TaskStatus, DownloadTaskStatus.DownloadSuccess);
            filter = filter & Filter.Eq(x => x.DataStatus, DownloadDataStatus.None);
            var update = Update.Set(x => x.DataStatus, DownloadDataStatus.Doing);
            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 更新数据状态
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<DownloadDetail> UpdateDataStatus(long id, DownloadDataStatus status)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.DataStatus, status)
                .Set(x => x.DownLoadTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion


        /// <summary>
        /// 获取一个批次最近的两笔下载任务（一笔核销下载，一笔退款下载）
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<DownloadDetail>> GetNewTwoTask(string stockId)
        {
            var filter = Filter.Eq(x => x.StockId, stockId);
            var sort = Sort.Descending(x => x.CreateTime);
            return await GetListAsync(filter: filter, sort: sort, limit: 2);
        }
    }
}