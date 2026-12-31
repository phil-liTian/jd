using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI
{
    /// <summary>
    /// 开放平台 批量核销卡券接口 入参
    /// </summary>
    public class BatchUseCouponParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 核销方【必传】
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 猫酷核销商户ID【商户核销三选一】
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CRM商户编号【商户核销三选一】
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号【商户核销三选一】
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 核销详情集合【必传】
        /// </summary>
        public List<BatchUseCoupon_In> UseInfoList { get; set; }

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
    }

    /// <summary>
    /// 券码Model
    /// </summary>
    public class BatchUseCoupon_In
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }
    }
}
