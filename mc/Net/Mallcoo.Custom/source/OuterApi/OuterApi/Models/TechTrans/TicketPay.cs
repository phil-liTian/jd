using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TechTrans
{
    /// <summary>
    /// 使用电子券
    /// </summary>
    public class TicketPayRequest
    {
        /// <summary>
        /// 会员号
        /// </summary>
        public string VipCode { get; set; }
        /// <summary>
        /// 兑换码
        /// </summary>
        public List<string> SerialId { get; set; }
        /// <summary>
        /// 本次兑换的金额(如无需验证，则传0.01)
        /// </summary>
        public decimal RedemptionAmount { get; set; }
        /// <summary>
        /// 销售信息
        /// </summary>
        public SalesDataTicket SalesData_Ticket { get; set; }
        /// <summary>
        /// 是否核销该电子券 默认true 核销处理
        /// </summary>
        public bool IsWriteOff { get; set; } = true;


        public class SalesDataTicket
        {
            /// <summary>
            /// 交易订单号（要求是唯一值）
            /// </summary>
            public string TransactionId { get; set; }
            /// <summary>
            /// 销售时间yyyyMMddhhmmss
            /// </summary>
            public string TxDateTime { get; set; }
            /// <summary>
            /// 商场编号
            /// </summary>
            public string MallId { get; set; }
            /// <summary>
            /// 店铺号
            /// </summary>
            public string StoreId { get; set; }
            /// <summary>
            /// 收银机号
            /// </summary>
            public string TillId { get; set; }
            /// <summary>
            /// 销售流水号
            /// </summary>
            public string DocNo { get; set; }
            /// <summary>
            /// 备注
            /// </summary>
            public string Remark { get; set; }
            /// <summary>
            /// 销售总金额
            /// </summary>
            public decimal TotalAmount { get; set; }

        }
        //public class TenderListItem
        //{
        //    public string TenderId { get; set; }
        //    public string TenderAmount { get; set; }
        //    public string Extended { get; set; }
        //}
        //public class ItemListItem
        //{
        //    public string ItemNo { get; set; }
        //}
    }
    /// <summary>
    /// 使用电子券
    /// </summary>
    public class TicketPayResponse
    {
        /// <summary>
        /// 防重复提交ID(唯一值)
        /// </summary>
        public string CRC { get; set; }
        /// <summary>
        /// 交易订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 能兑换的金额
        /// </summary>
        public string CanUseAmount
        {
            get
            {
                return canUseAmount.ToString();
            }
        }
        /// <summary>
        /// 能兑换的金额
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        public decimal canUseAmount { get; set; }
        /// <summary>
        /// 能兑换的折扣
        /// </summary>
        public string CanUseDiscount { get; set; }
        /// <summary>
        /// 电子券状态（0：未使用 1：已使用）
        /// </summary>
        public string TicketStatus { get; set; }
        /// <summary>
        /// 电子券交易时间
        /// </summary>
        public string TicketTxDateTime { get; set; }
        /// <summary>
        /// 电子券在此店铺核销
        /// </summary>
        public string Ticket_StoreId { get; set; }
    }
    
}