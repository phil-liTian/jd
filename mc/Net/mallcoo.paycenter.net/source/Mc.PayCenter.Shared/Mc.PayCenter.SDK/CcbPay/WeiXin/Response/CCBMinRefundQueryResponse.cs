using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.CcbPay
{
    /// <summary>
    /// 建行退款查询返回实体
    /// </summary>
    [XmlRoot("TX", Namespace = "", IsNullable = false)]
    public class CCBMinRefundQueryResponse
    {
        /// 请求序列码
        /// </summary>
        [JsonProperty("REQUEST_SN")]
        public string REQUEST_SN { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
        /// <summary>
        /// TX_CODE
        /// </summary>
        [JsonProperty("TX_CODE")]
        public string TX_CODE { get; set; }

        /// <summary>
        /// 返回码说明
        /// </summary>
        [HttpParam("RETURN_MSG")]
        [JsonProperty("RETURN_MSG")]
        public string RETURN_MSG { get; set; }

        /// <summary>
        /// 返回码
        /// </summary>
        [HttpParam("RETURN_CODE")]
        [JsonProperty("RETURN_CODE")]
        public string RETURN_CODE { get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        [JsonProperty("LANGUAGE")]
        public string LANGUAGE { get; set; }

        /// <summary>
        /// 订单信息
        /// </summary>
        public CCBRefundQueryTxInfo TX_INFO { get; set; }
    }

    /// <summary>
    /// 退款信息
    /// </summary>
    public class CCBRefundQueryTxInfo
    {
        /// <summary>
        /// 总页次
        /// </summary>
        [JsonProperty("TPAGE")]
        public string TPAGE { get; set; }
        /// <summary>
        /// 当前页次
        /// </summary>
        [JsonProperty("CUR_PAGE")]
        public string CUR_PAGE { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [XmlElement("LIST")]
        public List<CCBRefundQueryDetail> RefundList { get; set; }
        /// <summary>
        /// 提示信息
        /// </summary>
        [JsonProperty("NOTICE")]
        public string NOTICE { get; set; }
    }

    /// <summary>
    /// 退款详情
    /// </summary>
    public class CCBRefundQueryDetail
    {

        /// <summary>
        /// 交易日期
        /// </summary>
        [JsonProperty("TRAN_DATE")]
        public string TRAN_DATE { get; set; }

        /// <summary>
        /// 退款日期
        /// </summary>
        [JsonProperty("REFUND_DATE")]
        public string REFUND_DATE { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        [JsonProperty("ORDER_NUMBER")]
        public string ORDER_NUMBER { get; set; }

        /// <summary>
        /// 退款流水号
        /// </summary>
        [JsonProperty("REFUND_CODE")]
        public string REFUND_CODE { get; set; }

        /// <summary>
        /// 退款账号
        /// </summary>
        [JsonProperty("REFUND_ACCOUNT")]
        public string REFUND_ACCOUNT { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        [JsonProperty("PAY_AMOUNT")]
        public string PAY_AMOUNT { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        [JsonProperty("REFUNDEMENT_AMOUNT")]
        public string REFUNDEMENT_AMOUNT { get; set; }

        /// <summary>
        /// 柜台号
        /// </summary>
        [JsonProperty("POS_CODE")]
        public string POS_CODE { get; set; }

        /// <summary>
        /// 操作员
        /// </summary>
        [JsonProperty("USERID")]
        public string USERID { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
        /// <summary>
        /// 备注1
        /// </summary>
        [JsonProperty("REM1")]
        public string REM1 { get; set; }
        /// <summary>
        /// 备注2
        /// </summary>
        [JsonProperty("REM2")]
        public string REM2 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        [JsonProperty("PAY_MODE")]
        public string PAY_MODE { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [JsonProperty("Orig_Amt")]
        public string Orig_Amt { get; set; }
        /// <summary>
        /// 退款结算金额
        /// </summary>
        [JsonProperty("Txn_ClrgAmt")]
        public string Txn_ClrgAmt { get; set; }
        /// <summary>
        /// 退款手续费金额
        /// </summary>
        [JsonProperty("MrchCmsn_Amt")]
        public string MrchCmsn_Amt { get; set; }
        /// <summary>
        /// 银行流水号
        /// </summary>
        [JsonProperty("OriOvrlsttnEV_Trck_No")]
        public string OriOvrlsttnEV_Trck_No { get; set; }
        /// <summary>
        /// 商户流水号
        /// </summary>
        [JsonProperty("MsgRp_Jrnl_No")]
        public string MsgRp_Jrnl_No { get; set; }

        /// <summary>
        /// 卡属性位图
        /// </summary>
        [JsonProperty("Crd_Attr_Bmp_Def_ID")]
        public string Crd_Attr_Bmp_Def_ID { get; set; }

        /// <summary>
        /// 发卡行机构号
        /// </summary>
        [JsonProperty("DstCrd_IssuBnk_InsNo")]
        public string DstCrd_IssuBnk_InsNo { get; set; }

    }
}
