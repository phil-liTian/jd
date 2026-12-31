using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract.Request
{
    public class AliTmallOffLineOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 口碑用户ID
        /// </summary>
        public string BuyerUserId { get; set; }
        /// <summary>
        /// 口碑门店ID
        /// </summary>
        public string ShopId { get; set; }
        /// <summary>
        /// 口碑商圈ID
        /// </summary>
        public string AliMallId { get; set; }
        /// <summary>
        ///商家实收金额
        /// </summary>
        public decimal ReceiptAmount { get; set; }
        /// <summary>
        /// 商户识别类型
        /// </summary>
        public string MallCellType { get; set; }

        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 用户支付金额
        /// </summary>
        public decimal BuyerPayAmount { get; set; }
        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime GmtPayment { get; set; }
        /// <summary>
        ///外部商户订单号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 退款外部请求号
        /// </summary>
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 用户退款金额
        /// </summary>
        public decimal BuyerRefundAmount { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime GmtRefund { get; set; }

        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// 门店编号，商户侧系统内编号
        /// </summary>
        public string MallStoreId { get; set; }

        /// <summary>
        /// 积分倍数
        /// </summary>
        public string PointMultiple { get; set; }

        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return TradeNo;
        }
    }
}
