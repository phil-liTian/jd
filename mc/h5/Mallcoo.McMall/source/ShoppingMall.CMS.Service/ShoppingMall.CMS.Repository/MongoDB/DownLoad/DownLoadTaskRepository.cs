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
        /// 完成指定的一条导出任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="downloadUrl">下载完成路径</param>
        /// <returns></returns>
        public async Task ExportSuccess(long id, string downloadUrl, DownLoadType downLoadType)
        {
            var filter = Filter.Where(x => x.ID == id && x.DownLoadType == downLoadType && x.DownLoadStatus == DownLoadStatus.ExportIn);
            var update = Update.Set(x => x.DownLoadStatus, DownLoadStatus.ExportSuccess)
                               .Set(x => x.DownloadUrl, downloadUrl).Set(x=>x.ExportEndTime,DateTime.Now);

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
    }

    /// <summary>
    /// 下载任务 仓储 同步
    /// </summary>
    public class DownLoadTaskRepository : ShoppingMallBaseRepository_Mongo<DownLoadTask, long>
    {
    }
}
