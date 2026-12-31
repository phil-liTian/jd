using Mc.CardVoucher.Entity.Statistics;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.TS.Repository.Statistics
{
    /// <summary>
    /// 用户领取券数量统计（券模板维度）表 - 异步仓储
    /// </summary>
    public class UserGetRuleStatisticsRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<UserGetRuleStatistics, long>
    {
        #region 用户领取券数量统计（券模板维度）统计
        /// <summary>
        /// 用户领取券数量统计（券模板维度）统计
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券模板ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="platformType">券所属渠道</param>
        /// <param name="count">数量</param>
        /// <returns></returns>
        public async Task<UserGetRuleStatistics> Statistics(long mallID, long ruleID, long userID, int platformType, int count)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.RuleID == ruleID && x.UserID == userID);
            var update = Update.Inc(x => x.Count, count).Set(x => x.UpdateTime, DateTime.Now);
            UserGetRuleStatistics entity = await this.FindOneAndUpdateAsync(filter, update);

            #region 当没有时新增一条记录
            if (entity == null)
            {
                entity = GetEntity(mallID, ruleID, userID, platformType, count);
                try
                {
                    await this.InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
                    return entity;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再修改一次
                    entity = await this.FindOneAndUpdateAsync(filter, update);
                }
            }
            #endregion

            return entity;
        }

        /// <summary>
        /// 获取统计实体
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ruleID"></param>
        /// <param name="userID"></param>
        /// <param name="platformType"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private UserGetRuleStatistics GetEntity(long mallID, long ruleID, long userID, int platformType, int count)
        {
            UserGetRuleStatistics entity = new UserGetRuleStatistics()
            {
                MallID = mallID,
                RuleID = ruleID,
                UserID = userID,
                PlatformType = platformType,
                Count = count,
                UpdateTime = DateTime.Now
            };

            return entity;
        }
        #endregion
    }
}
