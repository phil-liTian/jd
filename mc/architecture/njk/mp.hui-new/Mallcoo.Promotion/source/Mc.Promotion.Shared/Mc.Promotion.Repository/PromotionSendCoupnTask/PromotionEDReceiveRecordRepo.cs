using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 每日投放统计
    /// </summary>
    public class PromotionEDReceiveRecordRepo : MallSPBaseRepository_Mongo<PromotionEDReceiveRecord, string>
    {
        #region 新增每日上限数据
        /// <summary>
        /// 新增每日上限数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="timeStamp">时间戳</param>
        /// <returns></returns>
        public async Task<PromotionEDReceiveRecord> UpdateGetCount(long mallID, long promotionID, long picmID, long timeStamp)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(PromotionEDReceiveRecord.PICMID), picmID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.PromotionID), promotionID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.MallID), mallID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.TimeStamp), timeStamp)
                );
            var data = await GetAsync(filter);
            #region 当没有时新增一条记录 注意唯一索引 PICMID+MallID+PromotionID+TimeStamp
            if (data == null)
            {
                data = new PromotionEDReceiveRecord
                {
                    MallID = mallID,
                    PICMID = picmID,
                    PromotionID = promotionID,
                    TimeStamp = timeStamp,
                    Count = 1
                };
                try
                {
                    await InsertAsync(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return data;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错,所以此处再获取一次
                    data = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }

            if (data == null) { return null; }

            #endregion

            var update = Update.Inc(nameof(PromotionEDReceiveRecord.Count), 1);
            return await FindOneAndUpdateAsync(filter, update);

        }

        #endregion
    }
}
