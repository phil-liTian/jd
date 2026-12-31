using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 导出数据任务
    /// </summary>
    public class ExportExcelRepo : MallSPBaseRepository_Mongo<ExportExcel, long>
    {
        #region 查询是否有存在数据
        /// <summary>
        /// 数据是否存在
        /// </summary>
        /// <param name="exportExcelType"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(ExportExcelType exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportExcelType), exportExcelType);
            return await base.ExistsAsync(filter: filter);
        }
        /// <summary>
        /// 数据是否存在
        /// </summary>
        /// <param name="exportExcelType"></param>
        /// <returns></returns>
        public async Task<bool> IsExistsV1(int exportExcelType)
        {
            var filter = Filter.And(
                            Filter.Eq(x => x.ExportExcelStatus, ExportExcelStatus.Queue),
                            Filter.Eq(x => x.ExportType, exportExcelType)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        public async Task<ExportExcel> GetOneOfExportExcel(ExportExcelType exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportExcelType), exportExcelType);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(ExportExcel.ID)));
        }
        #region 修改状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="status">修改状态</param>
        /// <param name="url">下载地址</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ModifyStatus(long id, ExportExcelStatus status, string url, string desc)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ID), id);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), status).Set(nameof(ExportExcel.DownloadUrl), url).Set(nameof(ExportExcel.Desc), desc);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 查询待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetOneOfExportExcelV2(ExportExcelType exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportType), (int)exportExcelType);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(ExportExcel.ID)));
        }
        public async Task<ExportExcel> GetOneOfExportExcelV3(int exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportType), exportExcelType);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(ExportExcel.ID)));
        }
    }
}
