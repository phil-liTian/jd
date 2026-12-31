using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository
{
    public interface ITuanBuyChanceRecordRepository
    {
        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task UpdateBuyChanceRecord(TuanBuyChanceRecord record, int count);

        /// <summary>
        /// 同步获取团购购买机会记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        TuanBuyChanceRecord GetTuanBuyChanceRecordSync(long mallId, long activityId, long userId);

        /// <summary>
        /// 获取团购购买机会记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        Task<TuanBuyChanceRecord> GetTuanBuyChanceRecord(long mallId, long userId, long activityId);
        /// <summary>
        ///同步更新购买记录 
        /// </summary>
        /// <param name="record"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        bool UpdateBuyChanceRecordSync(TuanBuyChanceRecord record, int count);
    }
}
