using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 导数据仓储
    /// </summary>
    public class ExportExcelRepo : MallSPBaseRepository_Mongo<ExportExcel, long>
    {
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlotV2(long userId, string queryString, int minute, ExportExcelType exportExcelType = ExportExcelType.PromotionReceiveList)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportType == (int)exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlotV3(long userId, string queryString, int minute, int exportExcelType)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportType == exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }

        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        /// <param name="exportExcelType">查询类型【兼容之前 默认查询报名记录】</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, ExportExcelType exportExcelType = ExportExcelType.SignRecordList)
        {
            var count = await base.CountAsync(x => x.UID == userId && x.ExportExcelType == exportExcelType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Expired);
            return count > 0;
        }


        #endregion
    }
}
