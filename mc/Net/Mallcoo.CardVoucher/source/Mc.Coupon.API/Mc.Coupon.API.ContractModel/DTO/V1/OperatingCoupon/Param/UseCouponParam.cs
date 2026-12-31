using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// [券核销接口]参数
    /// </summary>
    public class UseCouponParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称【必传】
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 核销商户ID【商户核销时必填】
        /// </summary>
        public long UseShopID { get; set; }

        /// <summary>
        /// 核销商户名称【商户核销时必填】
        /// </summary>
        public string UseShopName { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 核销来源【必传】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必传】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 核销详情集合【必传】
        /// </summary>
        public List<UseCoupon_Input> UseInfoList { get; set; }

        /// <summary>
        /// 核销人ID【必传】
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称【必传】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// POS机编号【选填】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人【选填】
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 订单金额（门槛金额，如果传入此字段，则在核销有门槛金额的券时会做校验，不符合的无法核销）【选填】
        /// </summary>
        public double? OrderAmount { get; set; }

        /// <summary>
        /// 支付方式（定制字段）
        /// </summary>
        public int? PayWay { get; set; }

        /// <summary>
        /// 支付币种（定制字段）
        /// </summary>
        public int? PayCurrency { get; set; }
    }
}
