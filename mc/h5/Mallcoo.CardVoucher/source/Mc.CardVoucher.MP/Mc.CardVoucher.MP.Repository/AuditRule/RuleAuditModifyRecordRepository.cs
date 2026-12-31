using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券模板审核更正记录表 异步仓储
    /// </summary>
    public class RuleAuditModifyRecordRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<RuleAuditModifyRecord, string>
    {
        //#region 获取指定审核记录对应的更正记录信息
        ///// <summary>
        ///// 获取指定审核记录对应的更正记录信息
        ///// </summary>
        ///// <param name="auditRecordID">审核记录ID</param>
        ///// <returns></returns>
        //public async Task<RuleAuditModifyRecord> GetByAudit(string auditRecordID)
        //{
        //    var filter = Filter.Where(x => x.AuditRecordID == auditRecordID);
        //    return await GetAsync(filter);
        //}
        //#endregion

        #region 获取指定券模板对应的最新一条更正信息
        /// <summary>
        /// 获取指定券模板对应的最新一条更正信息
        /// </summary>
        /// <param name="ruleID"></param>
        /// <returns></returns>
        public async Task<RuleAuditModifyRecord> GetByRuleAndNewest(long ruleID)
        {
            var filter = Filter.Where(x => x.RuleID == ruleID);
            var sort = Sort.Descending(x => x.UpdateTime);

            return await GetAsync(filter, sort: sort);
        }
        #endregion

        #region 新增更正记录信息
        /// <summary>
        /// 新增更正记录信息
        /// </summary>
        /// <param name="record">记录实体</param>
        /// <returns></returns>
        public async Task Add(RuleAuditModifyRecord record)
        {
            await InsertAsync(record);
        }
        #endregion
    }
}
