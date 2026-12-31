using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    ///资金进件账户实体
    /// </summary>
    public class FundApplyAccountModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }

        /// <summary>
        /// 进件账号
        /// </summary>
        public List<FundApplyAccountDetail> ApplyAccounts { get; set; }
    }
    /// <summary>
    /// 资金进件账号
    /// </summary>
    public class FundApplyAccountDetail
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 渠道扩展信息
        /// </summary>
        public string ChannelExtension { get; set; }

        /// <summary>
        /// 是否存在进件成功
        /// </summary>
        public bool IsExistApplySuccess { get; set; }

        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }
    }
}