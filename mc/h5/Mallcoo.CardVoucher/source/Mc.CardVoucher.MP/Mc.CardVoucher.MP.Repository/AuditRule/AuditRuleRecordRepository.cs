using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券模板审核记录表 异步仓储
    /// </summary>
    public class AuditRuleRecordRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<AuditRuleRecord, string>
    {
        #region 新增一条审核记录
        /// <summary>
        /// 新增一条审核记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(AuditRuleRecord entity)
        {
            await InsertAsync(entity);
        }
        #endregion

        #region 获取指定券模板的一条待处理审核记录
        /// <summary>
        /// 获取指定券模板的一条待处理审核记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="ruleID">券模板ID</param>
        /// <returns></returns>
        public async Task<AuditRuleRecord> GetPending(long mallID, long shopID, long ruleID)
        {
            var filter = Filter.Where(x => x.RuleID == ruleID && x.MallID == mallID && x.ShopID == shopID && !x.IsProcessed);
            return await GetAsync(filter);
        }
        #endregion

        #region 获取指定券模板的最新一条审核记录
        /// <summary>
        /// 获取指定券模板的最新一条审核记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券模板ID</param>
        /// <returns></returns>
        public async Task<AuditRuleRecord> GetNewest(long mallID, long ruleID)
        {
            var filter = Filter.Where(x => x.RuleID == ruleID && x.MallID == mallID);
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetAsync(filter, sort: sort);
        }
        #endregion

        #region 获取一批券模板的待处理驳回记录
        /// <summary>
        /// 获取一批券模板的待处理驳回记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleIDs">券模板ID集合</param>
        /// <returns></returns>
        public async Task<List<AuditRuleRecord>> GetProcessingByRuleIDs(long mallID, IEnumerable<long> ruleIDs)
        {
            var filter = Filter.Where(x => ruleIDs.Contains(x.RuleID) && x.MallID == mallID && !x.IsProcessed);
            var projection = Projection.Include(x => x.RuleID);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 处理指定审核记录
        /// <summary>
        /// 处理指定审核记录
        /// </summary>
        /// <param name="auditRuleRecordID">审核记录ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名</param>
        /// <returns></returns>
        public async Task Process(string auditRuleRecordID, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == auditRuleRecordID);
            var update = Update.Set(x => x.IsProcessed, true)
                .Set(x => x.UpdateID, updateID)
                .Set(x => x.UpdateName, updateName)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
