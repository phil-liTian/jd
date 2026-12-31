

using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 查询退款详情
    /// </summary>
    public class QueryRefundModel : TiktokAppletBaseModel
    {
        /// <summary>
        ///  返回业务代码
        /// </summary>
        public string error_code { get; set; }
        /// <summary>
        ///  返回业务代码描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        ///  退款查询结果列表，最多返回50条
        /// </summary>
        public List<DouYinMinPayRefundEntity> refund_list { get; set; }

        /// <summary>
        ///  系统退款单号，开放平台生成的退款单号
        /// </summary>
        public string refund_id { get; set; }

        /// <summary>
        ///  开发者系统生成的退款单号，与抖音开平退款单号 refund_id 唯一关联
        /// </summary>
        public string out_refund_no { get; set; }

        /// <summary>
        ///  退款金额，单位[分]
        /// </summary>
        public long refund_total_amount { get; set; }


        /// <summary>
        ///  退款状态 已退款- SUCCESS 退款失败- FAIL
        /// </summary>
        public string refund_status { get; set; }

        /// <summary>
        ///  退款时间，13 位毫秒时间戳，只有已退款才有退款时间
        /// </summary>
        public long refund_at { get; set; }

        /// <summary>
        ///  结果描述信息，如失败原因
        /// </summary>
        public string message { get; set; }
        /// <summary>
        ///  系统订单信息，开放平台生成的订单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        ///  商品单信息 (交易系统订单退款才有的信息)
        /// </summary>
        public List<DouYinMinItemOrderDetail> item_order_detail { get; set; }

        /// <summary>
        ///  退款审核信息
        /// </summary>
        public DouYinMinMerchantAuditDetail merchant_audit_detail { get; set; }
        /// <summary>
        ///  退款创建时间，13 位毫秒时间戳
        /// </summary>
        public long create_at { get; set; }
    }
    public class DouYinMinMerchantAuditDetail
    {
        /// <summary>
        ///  退款审核的最后期限，过期无需审核，自动退款，13 位 unix 时间戳，精度：毫秒
        /// </summary>
        public long refund_audit_deadline { get; set; }


        /// <summary>
        ///  退款审核状态
        ///  INIT：初始化
        ///  TOAUDIT：待审核
        ///  AGREE：同意
        ///  DENY：拒绝
        ///  OVERTIME：超时未审核自动同意
        /// </summary>
        public string audit_status { get; set; }

        /// <summary>
        ///  不同意退款信息
        /// </summary>
        public string deny_message { get; set; }

    }
    public class DouYinMinItemOrderDetail
    {

        /// <summary>
        /// 用户退款商品单数量
        /// </summary>
        public long item_order_quantity { get; set; }


        /// <summary>
        ///  本次退款的商品单
        /// </summary>
        public List<DouYinMinItemOrderDetail> item_order_detail { get; set; }
    }

    public class DouYinMinPayRefundEntity
    {

        /// <summary>
        ///  开发者系统生成的退款单号，与抖音开平退款单号 refund_id 唯一关联
        /// </summary>
        public string out_refund_no { get; set; }
        /// <summary>
        ///  退款金额，单位[分]
        /// </summary>
        public long refund_total_amount { get; set; }
        /// <summary>
        ///  退款状态
        /// </summary>
        public string refund_status { get; set; }

        /// <summary>
        ///  退款时间，13 位毫秒时间戳，只有已退款才有退款时间
        /// </summary>
        public long refund_at { get; set; }
        /// <summary>
        ///  抖音开平侧订单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        ///  商品单信息 (交易系统订单退款才有的信息)
        /// </summary>
        public List<DouYinMinItemOrderDetail> item_order_detail { get; set; }

        /// <summary>
        ///  退款审核信息
        /// </summary>
        public DouYinMinMerchantAuditDetail merchant_audit_detail { get; set; }
        /// <summary>
        ///  退款创建时间，13 位毫秒时间戳
        /// </summary>
        public long create_at { get; set; }

        /// <summary>
        ///  退款来源，仅交易2.0退款有来源，
        /// </summary>
        public long refund_source { get; set; }
    }
}
