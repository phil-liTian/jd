using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 任务
    /// </summary>
    [DependencyIoc(typeof(UserExportTaskService))]
    public class UserExportTaskService
    {
        /// <summary>
        /// 第三方VCode异步仓储
        /// </summary>
        private UserExportTaskRepository uetRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<UserExportTaskRepository>();
            }
        }

        #region 查询列表
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="uet">导出</param>
        /// <param name="createTimeBegin">导出时间</param>
        /// <param name="createTimeEnd">导出时间</param>
        /// <param name="pageSize">页记录</param>
        /// <param name="pageIndex">页码</param>
        /// <returns></returns>
        public async Task<Result<List<UserExportTask>>> GetExportList(UserExportTask uet, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            var data = await uetRepAsync.GetPageList(uet, createTimeBegin, createTimeEnd, pageSize, pageIndex);

            return new Result<List<UserExportTask>>() { Code = Enum.Code.Success, Count = data.Item2, Data = data.Item1 };
        }

        #endregion 

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="insertModel"></param>
        /// <returns></returns>
        public async Task TaskInsert(UserExportTask insertModel)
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
        public async Task<bool> GetByTimeSlot(long userID, string queryString, int minute, Enum.ExportTaskType exportTaskType)
        {
            return await uetRepAsync.SearchByTimeSlot(userID, queryString, minute, exportTaskType);
        }

        #endregion

        #region 导出任务状态处理
        /// <summary>
        /// 创建处于“排队中”的任务
        /// </summary>
        /// <param name="id">任务主键ID</param>
        /// <param name="downloadUrl">下载地址</param>
        /// <returns></returns>
        public async Task Success(long id, string downloadUrl)
        {
            await uetRepAsync.UpdateOneAsync(x => x.ID == id, u => u.Set(x => x.DownloadUrl, downloadUrl).Set(x => x.Status, ExportTaskStatus.ExportSuccess).Set(x => x.Desc,"导出成功."));
        }
        #endregion
    }
}
