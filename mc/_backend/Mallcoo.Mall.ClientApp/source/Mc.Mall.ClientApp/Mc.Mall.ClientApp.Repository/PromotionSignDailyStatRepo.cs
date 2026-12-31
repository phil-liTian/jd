using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    public class PromotionSignDailyStatRepo : MallSPBaseRepository_Mongo<PromotionSignDailyStat, string>
    {
        #region 统计

        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="statType">统计类型</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="createTimeCount">日期的天数</param>
        /// <param name="isConsume">true为核销，false为报名</param>
        /// <returns></returns>
        public async Task<bool> Statistics(string statType, long mallID, long shopID, long activityID, long userID, long createTimeCount, bool isConsume)
        {
            try
            {
                var filter = Filter.And(
                    Filter.Eq(t => t.StatType, statType),
                    Filter.Eq(t => t.MallID, mallID),
                    Filter.Eq(t => t.ShopID, shopID),
                    Filter.Eq(t => t.ActivityID, activityID),
                    Filter.Eq(t => t.UserID, userID),
                    Filter.Eq(t => t.CreateTimeCount, createTimeCount));
                UpdateDefinition<PromotionSignDailyStat> update = null;
                if (isConsume)
                {
                    //核销
                    update = Update.Inc(t => t.Count, 1).Set(t => t.UpdateTime, DateTime.Now);
                }
                else
                {
                    //报名
                    update = Update.Inc(t => t.SignCount, 1).Set(t => t.UpdateTime, DateTime.Now);
                }
                var dvs = await this.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
                return dvs != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region 查询统计

        /// <summary>
        /// 查询统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="userName">用户姓名</param>
        /// <param name="createTimeCount">日期的天数</param>
        /// <returns></returns>
        public async Task<List<PromotionSignDailyStat>> GetStatisticsList(long mallID, long shopID, long activityID, long userID, long createTimeCount, string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var res = new List<PromotionSignDailyStat>();
            try
            {
                var filter = Filter.And(
                    Filter.Eq(t => t.MallID, mallID),
                    Filter.Eq(t => t.ShopID, shopID),
                    Filter.Eq(t => t.ActivityID, activityID),
                    Filter.Eq(t => t.UserID, userID),
                    Filter.Eq(t => t.CreateTimeCount, createTimeCount));

                SortDefinition<PromotionSignDailyStat> sort = (sd == "desc" ? PromotionSignDailyStatRepo.Sort.Descending(t => t.ID) : PromotionSignDailyStatRepo.Sort.Ascending(t => t.ID));

                int limit = pageSize;
                int skip = (pageIndex - 1) * pageSize;
                return await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            }
            catch
            {
            }
            return res;
        }

        #endregion
    }
}
