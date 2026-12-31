using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 任务
    /// </summary>
    public class UserExportTaskService
    {
        /// <summary>
        /// 第三方VCode异步仓储
        /// </summary>
        private UserExportTaskRepository uetRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<UserExportTaskRepository>();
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
            //越权
            if (uet.MallID <= 0 && uet.GroupID <= 0)
            {
                return new Result<List<UserExportTask>>() { Code = Code.ParameterError, Message = "请传入项目ID或者集团ID" };
            }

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

        #region 将任务导出状态置为成功
        /// <summary>
        /// 将任务导出状态置为成功
        /// </summary>
        /// <param name="id">任务主键ID</param>
        /// <param name="downloadUrl">下载地址</param>
        /// <returns></returns>
        public async Task Success(long id, string downloadUrl)
        {
            await uetRepAsync.UpdateOneAsync(x => x.ID == id, u => u.Set(x => x.DownloadUrl, downloadUrl).Set(x => x.Status, ExportTaskStatus.ExportSuccess)
            .Set(x => x.Desc, "导出成功.").Set(x => x.ExportEndTime, DateTime.Now));
        }
        #endregion

        #region 将任务导出状态置为失败
        /// <summary>
        /// 将任务导出状态置为成功
        /// </summary>
        /// <param name="id">任务主键ID</param>
        /// <param name="desc">失败原因</param>
        /// <returns></returns>
        public async Task Fail(long id, string desc)
        {
            await uetRepAsync.UpdateOneAsync(x => x.ID == id, u => u.Set(x => x.Status, ExportTaskStatus.Failure).Set(x => x.Desc, desc).Set(x => x.ExportInTime, DateTime.Now));
        }
        #endregion

        /// <summary>
        /// 获取指定的下载明细
        /// </summary>
        /// <param name="id">下载任务ID</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public async Task<UserExportTask> GetByID(long id, long uid)
        {
            return await uetRepAsync.GetByID(id, uid);
        }

        /// <summary>
        /// 根据唯一标识获取下载明细
        /// </summary>
        /// <param name="uniqueId"></param>
        /// <returns></returns>
        public async Task<UserExportTask> GetByUniqueID(string uniqueId)
        {
            return await uetRepAsync.GetAsync(x => x.UniqueID == uniqueId);
        }
    }
}
