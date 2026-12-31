using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPVerification
{
    /// <summary>
    /// 券核销列表分页查询实体
    /// </summary>
    public class CouponVerfPageListParam : BasePageListParam
    {
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 商场券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 核销时间开始
        /// </summary>
        public DateTime? OperatorTimeBegin { get; set; }

        /// <summary>
        /// 核销时间结束
        /// </summary>
        public DateTime? OperatorTimeEnd{ get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 券渠道（猫酷券、微信券、……）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 操作对象【核销人】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 所属方类别（查询用）
        /// </summary>
        public BlevelType BlevelType { get; set; }
    }
}
