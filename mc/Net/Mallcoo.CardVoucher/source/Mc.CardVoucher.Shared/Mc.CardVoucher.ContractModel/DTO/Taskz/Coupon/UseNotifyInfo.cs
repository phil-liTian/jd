using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon
{
    /// <summary>
    /// 券核销消息队列通知实体
    /// </summary>
    public class UseNotifyInfo
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 券投放渠道枚举
        /// </summary>
        public CouponChangeChannelV2 ChannelEnumValue { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商场ID
        /// </summary>
        public long OperatorMallID { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销人名称
        /// </summary>
        public string OperatorName { get; set; }

        #region 渠道ID相关
        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        #endregion

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 投放ID加密值（与开放平台一致）
        /// </summary>
        public string PICMIDEncrypt { get; set; }

        /// <summary>
        /// 发券时间
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 流水号【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单金额【第三方核销的时候传入的】
        /// </summary>
        public double? OrderAmount { get; set; }

        #region 定制字段
        /// <summary>
        /// 支付方式（定制字段）
        /// </summary>
        public int? PayWay { get; set; }

        /// <summary>
        /// 支付币种（定制字段）
        /// </summary>
        public int? PayCurrency { get; set; }

        /// <summary>
        /// 支付人名币金额（定制字段）
        /// </summary>
        public decimal? PayRMBAmount { get; set; }

        /// <summary>
        /// 支付港币金额（定制字段）
        /// </summary>
        public decimal? PayHKDAmount { get; set; }
        #endregion

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool? IsThirdVCode { get; set; }
    }
}
