using Mc.Tuan.Entity;
using System.Runtime.Serialization;

namespace Mc.Tuan.MP.WebSite.Models.Model
{

    /// <summary>
    /// 分账列表返回参数
    /// </summary>
    public class ShareProfitListResponse : ResponseModel<List<ShareProfitDetailModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }


    public class ShareProfitDetailModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 团购订单编号
        /// </summary>
        public string TuanOrderId { get; set; }

        /// <summary>
        /// 团购订单明细单号
        /// </summary>
        public string TuanOrderItemId { get; set; }

        /// <summary>
        /// 团购分账单号
        /// </summary>
        public string TuanShareOrderId { get; set; }
        /// <summary>
        /// 支付中心分账单号
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 支付中心分账单列表地址
        /// </summary>
        public string PayShareOrderListUrl { get; set; }


        #region 分账相关信息

        /// <summary>
        /// 核销商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户分账金额(分)
        /// </summary>
        public long ShareAmount { get; set; }
        /// <summary>
        /// 分账收款方名称
        /// </summary>
        public string SharePayeeName { get; set; }


        /// <summary>
        /// 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
        /// </summary>
        public double MallCommissionRate { get; set; }

        /// <summary>
        /// 商场抽佣比例描述
        /// </summary>
        public string MallCommissionRateDesc { get; set; }


        /// <summary>
        /// 支付中心商场抽佣账号Id
        /// </summary>
        public long MallCommissionMchId { get; set; }

        /// <summary>
        /// 商场抽佣金额(分)
        /// </summary>
        public long MallCommissionAmount { get; set; }

        #endregion


        #region 券信息

        /// <summary>
        /// 券单价（分）
        /// </summary>
        public long CouponAmount { get; set; }

        /// <summary>
        /// 投放Id
        /// </summary>
        public long CouponPutId { get; set; }
        /// <summary>
        /// 卡券Id
        /// </summary>
        public long CouponId { get; set; }

        /// <summary>
        ///券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        ///券模板编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 卡券规则Id
        /// </summary>
        public long CVRID { get; set; }


        #endregion


        #region 买家信息
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }
        #endregion



        #region    状态相关

        /// <summary>
        /// 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
        /// </summary>
        public string ShareStatusDesc { get; set; }
        /// <summary>
        /// 是否可提现
        /// </summary>
        public string WithdrawStatusDesc { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public string CouponStatusDesc { get; set; }
        #endregion

        /// <summary>
        /// 券明细地址
        /// </summary>
        public string CouponDetailMpUrl { get; set; }

        #region 时间
        /// <summary>
        ///下单时间
        /// </summary>
        public string OrderTime { get; set; }

        /// <summary>
        ///支付时间
        /// </summary>
        public string PayTime { get; set; }

        /// <summary>
        ///分账完成时间
        /// </summary>
        public string ShareSuccessTime { get; set; }


        /// <summary>
        /// 核销时间
        /// </summary>
        public string UseTime { get; set; }
        #endregion


        //冗余字段

        /// <summary>
        /// 订单名称
        /// </summary>
        public string OrderName { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 核销类型
        /// </summary>
        public CouponVerificationType VerificationType { get; set; }

        /// <summary>
        /// 是否有退款
        /// </summary>
        public string RefundDesc { get; set; }

        /// <summary>
        /// 错误日志
        /// </summary>
        public string ErrMsg { get; set; }
    }


}
