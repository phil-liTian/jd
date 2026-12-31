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
    public class PromotionSignTotalStatRepo : MallSPBaseRepository_Mongo<PromotionSignTotalStat, string>
    {
        #region 统计

        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="statType">统计类型</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="isConsume">true为核销，false为报名</param>
        /// <returns></returns>
        public async Task<bool> Statistics(string statType, long mallID, long shopID, long activityID, long userID, bool isConsume)
        {
            try
            {
                var filter = Filter.And(
                    Filter.Eq(t => t.StatType, statType),
                    Filter.Eq(t => t.MallID, mallID),
                    Filter.Eq(t => t.ShopID, shopID),
                    Filter.Eq(t => t.ActivityID, activityID),
                    Filter.Eq(t => t.UserID, userID));
                UpdateDefinition<PromotionSignTotalStat> update = null;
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
        /// <returns></returns>
        public async Task<List<PromotionSignTotalStat>> GetStatisticsList(long mallID, long shopID, long activityID, long userID, string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var res = new List<PromotionSignTotalStat>();
            try
            {
                var filter = Filter.And(
                    Filter.Eq(t => t.MallID, mallID),
                    Filter.Eq(t => t.ShopID, shopID),
                    Filter.Eq(t => t.ActivityID, activityID),
                    Filter.Eq(t => t.UserID, userID));

                SortDefinition<PromotionSignTotalStat> sort = (sd == "desc" ? PromotionSignTotalStatRepo.Sort.Descending(t => t.ID) : PromotionSignTotalStatRepo.Sort.Ascending(t => t.ID));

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
