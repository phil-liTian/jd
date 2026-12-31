using Mc.Incentive.Task.Repository.Rule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    public class IncentiveAdvancedRuleService
    {
        #region 仓储
        public IncentiveAdvancedRuleRepositoryAsync iarRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>();
            }
        }
        #endregion

        #region Init

        private static readonly Lazy<IncentiveAdvancedRuleService> _lazy = new Lazy<IncentiveAdvancedRuleService>(() => { return new IncentiveAdvancedRuleService(); });
        public static IncentiveAdvancedRuleService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private IncentiveAdvancedRuleService() { }

        #endregion

        /// <summary>
        /// 退还库存
        /// </summary>
        /// <param name="id">IARID 满赠详细规则ID</param>
        /// <param name="sendARCount">需要退还的库存数量（正数）</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task CountRollBack(long id, int sendARCount)
        {
            await iarRep.CountRollBack(id, sendARCount);
        }
    }
}
