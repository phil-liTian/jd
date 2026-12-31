using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ITuanMarketRecordRepository
    {
        /// <summary>
        /// 获取用户营销记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        Task<TuanMarketRecord> GetTuanMarkeRecordByActivityId(long mallId, long userId, long activityId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task RecordInsertOrUpdateAsync(TuanMarketRecord record);
        /// <summary>
        /// 异步增加营销活动中的用户团购信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<int> AddRecordTuanInfoAsync(long id, long tuanId, int count);
        /// <summary>
        /// 异步增加营销活动中的用户团购购买数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<int> AddRecordTuanCountAsync(long id, long tuanId, int count);
        /// <summary>
        /// 同步回滚营销活动中的团购购买数
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <param name="activityId"></param>
        void DecreRecordTuanBuyCountSync(long userId, long tuanId, int count, long activityId);

    }
}
