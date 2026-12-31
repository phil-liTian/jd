using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Redeem.Model;
using Mc.Mall.Enum;
using Mc.Redeem.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Request
{
    public   class UpdateRedeemCodeRequest:BaseIDRequest
    {

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 发放方名称
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 兑换码发放数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 兑换码类型
        /// </summary>
        public RedeemType RedeemType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 是否已导出兑换码
        /// </summary>
        public ExportCodeStatus ExportCodeStatus { get; set; }
        /// <summary>
        /// 投放券
        /// </summary>
        public RedeemVoucherModel RedeemVoucher { get; set; }

        /// <summary>
        /// 兑换链接
        /// </summary>
        public RedeemLinkModel RedeemLink { get; set; }
    }
}
