using System.Threading.Tasks;
using Mc.Incentive.MP.Repository.UserTask;
using Mc.Mall.Entity;
using MongoDB.Repository;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 用户导出
    /// </summary>
    public class ExportExcelService
    {
        #region 仓储
        /// <summary>
        /// 导出数据-异步仓储
        /// </summary>
        private ExportExcelRepositoryAsync userExportRepAsync
        {
            get { return RepositoryContainer.Resolve<ExportExcelRepositoryAsync>(); }
        }

        #endregion

        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="queryString">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute)
        {
            return await userExportRepAsync.SearchByTimeSlot(userId: userId, queryString: queryString, minute: minute);
        }
        #endregion

        #region 新增数据
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(ExportExcel entity)
        {
            await userExportRepAsync.InsertAsync(entity);
        }

        #endregion 

    }
}
