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
    /// 每人库存
    /// </summary>
    public class PromotionUserReceiveRecordRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveRecord, string>
    {
        #region 有每人领取限制时判断是否达到限制
        /// <summary>
        /// 有限制时判断是否达到每人上限限制【True：达到了上限；False：未达到上限】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="maxCount">最多领取限制数量</param>
        /// <returns>True:达到上限；False:未达到上限</returns>
        public async Task<bool> IsAchieveUserReceiveCountLimit(long mallID, long promotionID, long picmID,long userID, long maxCount)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.PICMID, picmID),
                         Filter.Eq(x => x.PromotionID, promotionID),
                         Filter.Eq(x=>x.MallID,mallID),
                         Filter.Eq(x=>x.UserID,userID),
                         Filter.Gte(x => x.Count, (Int32)maxCount)
                );
           // 找到了数据则说明达到了上限
            var findEn = await base.GetAsync(filter);

            return findEn != null;
        }
        #endregion

        #region 给新增每人限制统计数量+1

        /// <summary>
        /// 给新增每人限制统计数量+1
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<PromotionUserReceiveRecord> UpdateUserGetCount(long mallID, long promotionID, long picmID, long userID)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.PICMID, picmID),
                         Filter.Eq(x => x.PromotionID, promotionID),
                         Filter.Eq(x => x.MallID, mallID),
                         Filter.Eq(x => x.UserID, userID)
                );
            var data = await this.GetAsync(filter);

            #region 如果找不到则新增

            if(data==null)
            {
                data = new PromotionUserReceiveRecord
                {
                    UserID = userID,
                    PICMID = picmID,
                    MallID = mallID,
                    PromotionID = promotionID,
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

            #region 给记录数+1

            var update = Update.Inc(nameof(PromotionUserReceiveRecord.Count), 1);
            return await this.FindOneAndUpdateAsync(filter, update);

            #endregion
        }

        #endregion


    }
}
