using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Basic
{
    /// <summary>
    /// 自动补全提示service
    /// </summary>
    public class AutoCompleteSuggestService
    {
        #region GetInstance
        private static Lazy<AutoCompleteSuggestService> _lazy = new Lazy<AutoCompleteSuggestService>(() => { return new AutoCompleteSuggestService(); });
        public static AutoCompleteSuggestService GetInstance => _lazy.Value;
        private AutoCompleteSuggestService() { }
        #endregion

        #region Init
        private CouponRuleRepositoryAsync CC_RuleRepAsypnc => RepositoryContainer.Resolve<CouponRuleRepositoryAsync>();
        #endregion

        #region 券模板 编号/名称 自动补全
        /// <summary>
        /// 券模板 编号/名称 自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleNo">券模板编号</param>
        /// <param name="name">券模板</param>
        /// <param name="platformType">券渠道类别</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="blevelType">所属方类别查询</param>
        /// <param name="shopID">商户ID查询（商户券）</param>
        /// <returns></returns>
        public async Task<List<CouponRule>> AutoCompleteSuggestForRuleAll(long mallID, string ruleNo, string name
            , int platformType = 0, long groupID = 0, BlevelType blevelType = BlevelType.Mall, long shopID = 0)
        {
            return await CC_RuleRepAsypnc.AutoCompleteSuggest(mallID, ruleNo, name, platformType, groupID, blevelType, shopID);
        }
        #endregion
    }
}
