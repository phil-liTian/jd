using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 商户支付渠道基础配置编辑实体
    /// </summary>
    public class ShopChannelBaseConfigEditModel
    {
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long AccountId { get; set; }

        /// <summary>
        /// 电商收付通是否启用
        /// </summary>
        public bool WxBusinessEnabled { get; set; }

        /// <summary>
        /// 保证金类型	
        /// </summary>
        public ShopDepositType DepositType { get; set; }

        /// <summary>
        /// 保证金类型	
        /// </summary>
        public decimal DepositAmount { get; set; }

        /// <summary>
        /// 商圈收付通是否启用
        /// </summary>
        public bool WxbCircleEnabled { get; set; }

        /// <summary>
        /// 手续费类型	
        /// </summary>
        public ShopChargeType ChargeType { get; set; }

        /// <summary>
        /// 全场交易手续费费率（千分比）
        /// </summary>
        public double CricleChargeRate { get; set; }

        /// <summary>
        /// 四方聚合是否启用
        /// </summary>
        public bool JdaEnabled { get; set; }
        /// <summary>
        /// 商户承担息费
        /// </summary>
        public bool MerchantFee { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int InitVersion { get; set; }
    }
}