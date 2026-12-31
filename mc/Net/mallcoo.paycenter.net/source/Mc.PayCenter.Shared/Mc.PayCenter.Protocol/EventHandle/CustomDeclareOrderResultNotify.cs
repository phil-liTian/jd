using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.CustomDeclare;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.EventHandle
{
    /// <summary>
    /// 报关结果通知
    /// exchange:pay.customdeclare.declare.result.notify routekey:业务，请参照在支付中心创建的业务名称
    /// </summary>
    public class CustomDeclareOrderResultNotify : PayOrderBase
    {
        /// <summary>
        /// 应用id
        /// </summary>
        public int PayTargetId { get; set; }

        /// <summary>
        /// 业务申报单号
        /// </summary>
        public string CustomDeclareOrderNo { get; set; }

        /// <summary>
        /// 支付中心申报单号
        /// </summary>
        public string CustomDeclareOrderId { get; set; }

        /// <summary>
        /// 渠道支付单号
        /// </summary>
        public string PayTransactionId { get; set; }

        /// <summary>
        /// 商户在海关登记的备案号
        /// </summary>
        public string MchCustomsNo { get; set; }

        /// <summary>
        /// 海关
        /// </summary>
        public string Customs { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 子单金额，以分为单位
        /// </summary>
        public int OrderFee { get; set; }

        /// <summary>
        /// 关税，以分为单位，非必填项，不会提交给海关
        /// </summary>
        public int Duty { get; set; }

        /// <summary>
        /// 物流费用，以分为单位
        /// </summary>
        public int TransportFee { get; set; }

        /// <summary>
        /// 商品费用，以分为单位
        /// </summary>
        public int ProductFee { get; set; }

        /// <summary>
        /// 申报状态
        /// </summary>
        public CustomDeclareOrderState CustomDeclareOrderState { get; set; }

        /// <summary>
        /// 申报结果说明
        /// </summary>
        public string Explanation { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public string ModifyTime { get; set; }

        /// <summary>
        /// 订购人和支付人身份信息校验结果
        /// </summary>
        public CertCheckResultState CertCheckResultState { get; set; }

        /// <summary>
        /// 验核机构包括：银联-UNIONPAY 网联-NETSUNION其他-OTHERS(如余额支付，零钱通支付等)
        /// </summary>
        public string VerifyDepartment { get; set; }

        /// <summary>
        /// 交易流水号，来自验核机构，如银联记录的交易流水号，供商户报备海关
        /// </summary>
        public string VerifyDepartmentradeId { get; set; }
    }
}
