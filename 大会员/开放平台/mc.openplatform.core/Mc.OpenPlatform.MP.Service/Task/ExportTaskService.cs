using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service
{
    /// <summary>
    /// 任务
    /// </summary>
    public class ExportTaskService
    {
        /// <summary>
        /// 第三方VCode异步仓储
        /// </summary>
        private ExportTaskRepository uetRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ExportTaskRepository>();
            }
        }

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="insertModel"></param>
        /// <returns></returns>
        public async Task TaskInsert(ExportExcel insertModel)
        {
            await uetRepAsync.InsertAsync(insertModel);
        }
        #endregion

        #region 查询当前用户当前条件是否在限定时间内再次使用

        /// <summary>
        /// 查询当前用户当前条件是否在限定时间内再次使用
        /// </summary>
        /// <param name="userID">用户</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间</param>
        /// <returns></returns>
        public async Task<bool> GetByTimeSlot(long userID, string queryString, int minute, ExportExcelType exportTaskType)
        {
            return await uetRepAsync.SearchByTimeSlot(userID, queryString, minute, exportTaskType);
        }

        #endregion  
    }
}
