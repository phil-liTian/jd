using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 每人每日
    /// </summary>
    public class PromotionUserEDReceiveRecordRepo : MallSPBaseRepository_Mongo<PromotionUserEDReceiveRecord, string>
    {

        #region 查询每人每日
        /// <summary>
        /// 批量查询当前用户当天的券领取记录。
        /// </summary>
        public Task<List<PromotionUserEDReceiveRecord>> GetUserDayReceiveRecords(long mallID, long promotionID,
            List<long> picmIDs, long userID, long timeStamp)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.MallID, mallID),
                Filter.Eq(x => x.PromotionID, promotionID),
                Filter.In(x => x.PICMID, picmIDs),
                Filter.Eq(x => x.UserID, userID),
                Filter.Eq(x => x.TimeStamp, timeStamp));
            return base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 是否达到每人每日领取限制【True:达到了限制；False:未达到】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="timeStamp">日期戳</param>
        /// <param name="maxCount">最多领取量</param>
        /// <returns></returns>
        public async Task<bool> IsAchieveUserDayReceiveCountLimit(long mallID, long promotionID, long picmID, long userID,long timeStamp, long maxCount)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.PICMID, picmID),
                         Filter.Eq(x => x.PromotionID, promotionID),
                         Filter.Eq(x=>x.MallID,mallID),
                         Filter.Eq(x=>x.UserID,userID),
                         Filter.Eq(x=>x.TimeStamp,timeStamp),
                         Filter.Gte(x => x.Count, (Int32)maxCount)
                );
            // 
            var findEn = await base.GetAsync(filter);

            return findEn != null;
        }
        #endregion

        #region 每人每日统计数量+1
        /// <summary>
        /// 每人每日统计数量+1
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="timeStamp">时间戳</param>
        /// <returns></returns>
        public async Task<PromotionUserEDReceiveRecord> UdpateUserGetCountByDay(long mallID, long promotionID, long picmID, long userID, long timeStamp)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.PICMID, picmID),
                         Filter.Eq(x => x.PromotionID, promotionID),
                         Filter.Eq(x => x.MallID, mallID),
                         Filter.Eq(x => x.UserID, userID),
                         Filter.Eq(x => x.TimeStamp, timeStamp)
                );
            var data = await GetAsync(filter);

            #region 当前没有时，新增一条领取记录
            if (data == null)
            {
                data = new PromotionUserEDReceiveRecord
                {
                    MallID = mallID,
                    PICMID = picmID,
                    UserID = userID,
                    TimeStamp = timeStamp,
                    PromotionID= promotionID,
                    Count = 1
                };
                try
                {
                    await InsertAsync(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return data;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    data = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }
            if (data == null) { return null; }
            #endregion

            var update = Update.Inc(nameof(PromotionUserEDReceiveRecord.Count), 1);
            return await FindOneAndUpdateAsync(filter, update);

        }
        #endregion

    }
}
