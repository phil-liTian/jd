using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 查询卡券投放情况的入参
    /// </summary>
    public class PutInCouponManageParam : BaseParam
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商户ID【商户券有值】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板ID【券渠道自己的模板ID】
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券模板ID【券中心的模板ID】
        /// </summary>
        public long CCRuleID { get; set; }

        /// <summary>
        /// 集团券模板ID【券中心的模板ID】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        public int PutInChannelID { get; set; }

        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券投放商场ID集合
        /// </summary>
        public List<long> PICMMallIDList { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        /// <summary>
        /// 当前后台层级
        /// </summary>
        public MPLevelType MPLevelType { get; set; }

        /// <summary>
        /// 所属方类别（查询用）
        /// </summary>
        public BlevelType BlevelType { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 显示条数
        /// </summary>
        public int PageSize { get; set; }
    }
}
