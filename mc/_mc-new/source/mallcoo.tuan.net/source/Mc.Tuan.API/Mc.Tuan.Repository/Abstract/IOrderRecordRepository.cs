using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IOrderRecordRepository
    {
        /// <summary>
        /// 异步判断记录是否存在
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        Task<bool> ExistsAsync(long userId, long mallId);
        /// <summary>
        /// 同步判断记录是否存在
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        bool ExistsSync(long userId, long mallId);
        /// <summary>
        /// 异步修改提醒状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isRemind">是否提醒</param>
        /// <returns></returns>
        Task UpdateRemindStatusAsync(long userId, long mallId, bool isRemind);
        /// <summary>
        /// 同步修改提醒状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isRemind">是否提醒</param>
        /// <returns></returns>
        void UpdateRemindStatusSync(long userId, long mallId, bool isRemind);
        /// <summary>
        /// 是否需要提醒
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<bool> GetIsNeedRemaind(long userId, long mallId);
        /// <summary>
        /// 异步新增
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task Add(OrderRecord record);
        /// <summary>
        /// 同步新增
        /// </summary>
        /// <param name="record"></param>
        void AddSync(OrderRecord record);
    }
}
