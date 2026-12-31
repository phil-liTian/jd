using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 订单查询结果
    /// </summary>
    public class JdaPayOrderQueryResult
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNum { get; set; }

        /// <summary>
        /// 用户请求流水号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 订单状态 INT ：交易处理中 SUCCESS：成功 FAIL ：失败 REFUND：已退款 CANCEL：已撤销 CLOSE 已撤销
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 交易类型 交易子类型普通NORMAL NORMAL 同步分账 LEDGERSYN 异步分账LEDGERASYN
        /// </summary>
        public string subOrderType { get; set; }

        /// <summary>
        /// 订单分账状态 分账完结，已分账未分完,待分账,分账失败
        /// </summary>
        public string ledgerStatus { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public string orderAmount { get; set; }

        /// <summary>
        /// 交易手续费
        /// </summary>
        public string tradeFee { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        public string completeTime { get; set; }

        /// <summary>
        /// 用户openID
        /// </summary>
        public string openID { get; set; }

        /// <summary>
        /// 支付单信息
        /// </summary>
        public List<PayRecord> PayRecordList { get; set; }

    }

    /// <summary>
    /// 支付单信息
    /// </summary>
    public class PayRecord
    {
        /// <summary>
        /// 银行流水号
        /// </summary>
        public string bankRequestNum { get; set; }

        /// <summary>
        /// 银行订单号
        /// </summary>
        public string bankTradeNum { get; set; }

        /// <summary>
        /// 支付单订状态 INT ：交易处理中 SUCCESS：成功 FAIL ：失败  REFUND：已退款 Paying（输入密码支付中
        /// </summary>
        public string payStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string payWay { get; set; }

        /// <summary>
        /// 支付类型 PAYPAYPAY：支付 REFUND 退款
        /// </summary>
        public string payType { get; set; }

        /// <summary>
        /// 支付单金额
        /// </summary>
        public string amount { get; set; }

        /// <summary>
        /// 支付备注
        /// </summary>
        public string payRemark { get; set; }

        /// <summary>
        /// 商户退款请求流水号
        /// </summary>
        public string refundRequestNum { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public string refundTime { get; set; }

    }
}
