using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class ExportExcelRepo : MallSPBaseRepository_Mongo<ExportExcel, long>
    {
        #region 查询待导出的用户数据
        /// <summary>
        /// 查询待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetOneOfExportExcel(ExportExcelType exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportExcelType), exportExcelType);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(ExportExcel.ID)));
        }

        /// <summary>
        /// 查询待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetOneOfExportExcel(int exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.Queue) & Filter.Eq(nameof(ExportExcel.ExportType), exportExcelType);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn).Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: Sort.Ascending(nameof(ExportExcel.ID)));
        }

        /// <summary>
        /// 查询待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetxportExcel(long id,string userName,int exportExcelType)
        {
            var filter = Filter.Eq(nameof(ExportExcel.ID), id)
                & Filter.Eq(nameof(ExportExcel.UserName), userName)
                & Filter.Eq(nameof(ExportExcel.ExportType), exportExcelType);

            return await base.GetAsync(filter: filter);
        }

        #endregion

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
            var filter = Filter.Eq(nameof(ExportExcel.ID), id);
            var update = Update.Set(nameof(ExportExcel.ExportExcelStatus), status).Set(nameof(ExportExcel.DownloadUrl), url).Set(nameof(ExportExcel.Desc), desc);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, int exportExcelType)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportType == exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }

        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userName">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlot2(string userName, string queryString, int minute, int exportExcelType)
        {
            var count = await base.CountAsync(x => x.UserName == userName && x.ExportType == exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }

        #endregion
    }
}
