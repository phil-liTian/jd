using Mc.Incentive.Repository.Mongo;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Repository
{
    /// <summary>
    /// 导出用户数据
    /// </summary>
    public class ExportExcelRepository: MallSPBaseRepository_Mongo<ExportExcel,long>
    {
        #region 查询待导出的用户数据
        /// <summary>
        /// 查询待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetOneOfExportExcel()
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportExcelType), ExportExcelType.IncentiveList);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update,sort:Sort.Ascending(nameof(ExportExcel.ID)));
        }

        #endregion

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
            var filter = Filter.Eq(nameof(ExportExcel.ID),id);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), status).Set(nameof(ExportExcel.DownloadUrl), url).Set(nameof(ExportExcel.Desc), desc);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

    }
}
