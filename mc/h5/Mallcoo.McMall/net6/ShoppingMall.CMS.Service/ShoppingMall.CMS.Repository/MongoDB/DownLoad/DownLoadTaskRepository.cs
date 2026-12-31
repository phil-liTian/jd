using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 下载任务 仓储 异步
    /// </summary>
    public class DownLoadTaskRepositoryAsync : ShoppingMallBaseRepositoryAsync_Mongo<DownLoadTask, long>
    {
        /// <summary>
        /// 创建一条下载任务
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task CreateExportTask(DownLoadTask entity)
        {
            await this.InsertAsync(entity);
        }

        /// <summary>
        /// 获取一条指定类型的待处理导出任务
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<DownLoadTask> FindWait(DownLoadType type)
        {
            var filter = Filter.Where(x => x.CreateTime >= DateTime.Now.AddDays(-3) && x.DownLoadStatus == DownLoadStatus.Queue && x.DownLoadType == type);
            var update = Update.Set(x => x.DownLoadStatus, DownLoadStatus.ExportIn).Set(x => x.Desc, "开始导出").Set(x => x.ExportInTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 完成指定的一条导出任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="downloadUrl">下载完成路径</param>
        /// <returns></returns>
        public async Task ExportSuccess(long id, string downloadUrl, DownLoadType downLoadType)
        {
            var filter = Filter.Where(x => x.ID == id && x.DownLoadType == downLoadType && x.DownLoadStatus == DownLoadStatus.ExportIn);
            var update = Update.Set(x => x.DownLoadStatus, DownLoadStatus.ExportSuccess).Set(x => x.Desc, "导出完成")
                               .Set(x => x.DownloadUrl, downloadUrl).Set(x => x.ExportEndTime, DateTime.Now);

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 将指定的一条导出任务置为失败
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="desc">错误描述</param>
        /// <returns></returns>
        public async Task ExportFail(long id, string desc, DownLoadType downLoadType)
        {
            var filter = Filter.Where(x => x.ID == id && x.DownLoadType == downLoadType && x.DownLoadStatus == DownLoadStatus.ExportIn);
            var update = Update.Set(x => x.DownLoadStatus, DownLoadStatus.Failure).Set(x => x.Desc, desc).Set(x => x.ExportEndTime, DateTime.Now);

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 将指定的一条导出任务置为导出中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task ExportIn(long id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.DownLoadStatus, DownLoadStatus.ExportIn).Set(x => x.Desc, desc).Set(x => x.ExportInTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }


        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="filterExp">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string filterExp, int minute, DownLoadType downLoadType)
        {
            var list = await base.GetListAsync(x => x.UID == userId && x.DownLoadType == downLoadType && x.FilterExp == filterExp && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.DownLoadStatus != DownLoadStatus.Failure);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        #endregion
    }

    /// <summary>
    /// 下载任务 仓储 同步
    /// </summary>
    public class DownLoadTaskRepository : ShoppingMallBaseRepository_Mongo<DownLoadTask, long>
    {
    }
}
