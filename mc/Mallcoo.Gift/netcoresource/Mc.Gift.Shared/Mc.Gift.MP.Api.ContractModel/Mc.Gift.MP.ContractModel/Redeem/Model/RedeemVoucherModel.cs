using Mc.Redeem.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Model
{
    public  class RedeemVoucherModel
    {
        /// <summary>
        /// 投放券规则ID
        /// </summary>
        public long VoucherRuleID { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInVoucherID { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string VoucherNo { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public VoucherType VoucherType { get; set; }
        /// <summary>
        /// 券类型名称
        /// </summary>
        public string VoucherTypeName { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }
        /// <summary>
        /// 库存量
        /// </summary>
        public int StoreCount { get; set; }
        /// <summary>
        /// 可用数量
        /// </summary>
        public int AvailableCount { get; set; }
        /// <summary>
        /// 投放数量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 投放数量
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 券发放方
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 是否能口令核销
        /// </summary>
        public bool IsVerification { get; set; }
    }
}
