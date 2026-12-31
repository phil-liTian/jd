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
    /// 每日库存
    /// </summary>
    public class PromotionEDReceiveRecordRepo : MallSPBaseRepository_Mongo<PromotionEDReceiveRecord, string>
    {
        #region 查询每日是否达到上限
        /// <summary>
        /// 查询每日是否达到上限【True：达到了上限；False：未达到上限】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="timeStamp">日期戳</param>
        /// <param name="maxCount">每日领取限制</param>
        /// <returns></returns>
        public async Task<bool> IsAchieveReceiveCountLimit(long mallID,long promotionID,long picmID, long timeStamp, long maxCount)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(PromotionEDReceiveRecord.PICMID), picmID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.PromotionID), promotionID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.MallID), mallID),
                Filter.Eq(nameof(PromotionEDReceiveRecord.TimeStamp), timeStamp),
                Filter.Gte(x => x.Count, (Int32)maxCount)
                );
            var findEn= await GetAsync(filter);

            // 找到了数据则说明达到领取条件，如果找不到数据则说明未达到
            return findEn != null;
        }


        #endregion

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
