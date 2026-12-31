using System.Collections.Generic;
using System.Linq;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 小票消费记录视图传入实体
    /// </summary>
    public class GetCBHListParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 当前选中的满赠基础规则实体
        /// </summary>
        public IncentiveBaseRuleEntity IBRModel { get; set; }

        /// <summary>
        /// 当前选中的满赠详细规则实体
        /// </summary>
        public IncentiveAdvancedRuleEntity IARModel { get; set; }

        /// <summary>
        /// 小票实体集合（如果此集合有值，则直接用此集合做各种状态的标识，若此集合没值，则自动按照规则获取对应小票集合）
        /// </summary>
        public List<ConsBonusHistoryEntity> ConsBonusHistoryList { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public List<long> MallIDList { get; set; }
        
        /// <summary>
        /// 验证参数
        /// </summary>
        /// <returns></returns>
        public virtual bool IsValid() => MallIDList != null && MallIDList.Any();
    }
}