using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    public class ExportTaskRepository : SPMallBaseRepositoryAsync_Mongo<ExportExcel, long>
    {
        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, ExportExcelType exportTaskType)
        {
            var list = await base.GetListAsync(x => x.UID == userId && x.ExportExcelType == exportTaskType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute));
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        #endregion
    }
}
