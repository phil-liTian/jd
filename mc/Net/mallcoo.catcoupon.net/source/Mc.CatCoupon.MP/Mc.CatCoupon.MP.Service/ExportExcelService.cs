using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    [DependencyIoc(typeof(ExportExcelService))]
    public class ExportExcelService
    {
        private ExportExcelRespository exportExcelRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<ExportExcelRespository>();
            }
        }

        /// <summary>
        /// 创建一条下载任务
        /// </summary>
        /// <param name="mallID">shangchangID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="exportExcelType">导出类别</param>
        /// <returns></returns>
        public async Task<Mc.Mall.Entity.ExportExcel> CreateExportTask(long mallID, long userID, string filterExp, Mall.Enum.ExportExcelType exportExcelType)
        {
            Mc.Mall.Entity.ExportExcel exportExcel = new Mall.Entity.ExportExcel()
            {
                CreateTime = DateTime.Now,
                ExportExcelStatus = Mall.Enum.ExportExcelStatus.Queue,
                ExportExcelType = exportExcelType,
                ExportInTime = DateTime.Now,
                MallID = mallID,
                UID = userID,
                FilterExp = filterExp
            };

            await exportExcelRepAsync.CreateExportTask(exportExcel);

            return exportExcel;
        }

        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="conditions">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, Mc.Mall.Enum.ExportExcelType exportTaskType)
        {
            return await exportExcelRepAsync.SearchByTimeSlot(userId, queryString, minute, exportTaskType);
        }

        #endregion
    }
}
