using Mall.Entity;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.SPMall
{
    /// <summary>
    /// 下载中心表 -异步仓储
    /// </summary>
    public class ExportExcelRepositoryAsync : SP_MallBaseReaderRepositoryAsync_Mongo<ExportExcel, long>
    {
        /// <summary>
        /// 创建一条下载任务
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task CreateExportTask(ExportExcel entity)
        {
            await this.InsertAsync(entity);
        }

        /// <summary>
        /// 完成指定的一条导出任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="downloadUrl">下载完成路径</param>
        /// <returns></returns>
        public async Task ExportSuccess(long id, string downloadUrl, ExportExcelType exportExcelType)
        {
            var filter = Filter.Where(x => x.ID == id && x.ExportExcelType == exportExcelType && x.ExportExcelStatus == ExportExcelStatus.ExportIn);
            var update = Update.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                               .Set(x => x.DownloadUrl, downloadUrl);

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 将指定的一条导出任务置为失败
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="desc">错误描述</param>
        /// <returns></returns>
        public async Task ExportFail(long id, string desc, ExportExcelType exportExcelType)
        {
            var filter = Filter.Where(x => x.ID == id && x.ExportExcelType == exportExcelType && x.ExportExcelStatus == ExportExcelStatus.ExportIn);
            var update = Update.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, desc);

            await this.UpdateOneAsync(filter, update);
        }
    }
}
