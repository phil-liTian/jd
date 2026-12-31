using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.CustomDeclare
{
    /// <summary>
    /// 获取报关单信息返回参数
    /// </summary>
    public class GetCustomDeclareOrderInfoResponse
    {
        /// <summary>
        ///原始请求,跨境电商平台企业向支付企业发送的原始信息
        /// </summary>
        public string InitalRequest { get; set; }

        /// <summary>
        /// 原始响应：支付企业向跨境电商平台企业反馈的原始信息
        /// </summary>
        public string InitalResponse { get; set; }

        /// <summary>
        /// 支付企业代码，支付企业的海关注册登记编号。财付通默认：4403169D3W
        /// </summary>
        public string PayCode { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string PayTransactionId { get; set; }
        /// <summary>
        ///实际交易金额
        /// </summary>
        public long TotalAmount { get; set; }

        /// <summary>
        ///实际交易币制（海关编码）
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        ///  验核机构包括：1:银联-UNIONPAY,2: 网联-NETSUNION,3:其他-OTHERS(如余额支付，零钱通支付等)
        /// </summary>
        public int VerDept { get; set; }

        /// <summary>
        /// 验核机构描述
        /// </summary>
        public string VerDeptDesc { get; set; }

        /// <summary>
        /// 户支付的类型。1-APP 2-PC 3-扫码 4-其他
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        ///支付类型描述
        /// </summary>
        public string PayTypeDesc { get; set; }
        /// <summary>
        /// 交易成功时间
        /// </summary>
        public string TradingTime { get; set; }

        /// <summary>
        /// 支付原始数据表体
        /// </summary>
        public List<PayExchangeInfo> PayExchangeInfoList { get; set; }
    }

    /// <summary>
    /// 支付原始数据
    /// </summary>
    public class PayExchangeInfo
    {
        /// <summary>
        /// 商品信息
        /// </summary>
        public List<CustomDeclareGoodsInfo> GoodsInfoList { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 收款账号
        /// </summary>
        public string RecpMchNo { get; set; }

        /// <summary>
        ///收款企业代码
        /// </summary>
        public string RecpCode { get; set; }
        /// <summary>
        /// 收款企业名称
        /// </summary>
        public string RecpName { get; set; }
    }


    /// <summary>
    /// 报关商品信息
    /// </summary>
    public class CustomDeclareGoodsInfo
    {
        /// <summary>
        /// 商品的名称
        /// </summary>
        public string Gname { get; set; }

        /// <summary>
        /// 填写说明：商户自编的分类，可支持最短一级，最长二级的分类。如为二级类目，以/间隔
        /// </summary>
        public string ItemLink { get; set; }
    }
}
