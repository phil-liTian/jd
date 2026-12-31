using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TechTrans
{
    /// <summary>
    /// 退还电子券
    /// </summary>
    public class TicketReturnRequest
    {
        /// <summary>
        /// 需要退的交易订单号
        /// </summary>
        public string Parent_TransactionId { get; set; }
        /// <summary>
        /// 商场号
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
    }
    /// <summary>
    /// 退还电子券
    /// </summary>
    public class TicketReturnResponse
    {
        /// <summary>
        /// 电子券订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 券信息
        /// </summary>
        public List<TicketInfo> TicketInfo_List { get; set; }

        public class TicketInfo
        {
            /// <summary>
            /// 电子券ID
            /// </summary>
            public string TicketId { get; set; }
            /// <summary>
            /// 电子券描述
            /// </summary>
            public string TicketDesci { get; set; }
            /// <summary>
            /// 兑换码
            /// </summary>
            public string SerialId { get; set; }
            /// <summary>
            /// 电子券种类（0：现金券  1：折扣券  3：核销券  4：时效券）
            /// </summary>
            public string TicketType { get; set; }
            /// <summary>
            /// 最小能抵多少金额
            /// </summary>
            public string MinAmt { get; set; }
            /// <summary>
            /// 增加多少钱能用这张券
            /// </summary>
            public string IncreaseAmt { get; set; }
            /// <summary>
            /// 最多能抵多少金额
            /// </summary>
            public string MaxAmt { get; set; }
            /// <summary>
            /// 折扣比例
            /// </summary>
            public string Discount { get; set; }
            /// <summary>
            /// 生效日期
            /// </summary>
            public string EffectDate { get; set; }
            /// <summary>
            /// 过期日期
            /// </summary>
            public string ExpiryDate { get; set; }
            /// <summary>
            /// 备注
            /// </summary>
            public string Remark { get; set; }
        }
    }
}