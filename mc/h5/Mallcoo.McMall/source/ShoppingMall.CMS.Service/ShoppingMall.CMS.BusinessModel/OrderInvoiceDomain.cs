using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderInvoiceDomain
    {
        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 抬头类型
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public string InvoiceContent { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNO { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }


        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人 电话
        /// </summary>
        public string ReceiverTel { get; set; }

        /// <summary>
        /// 邮寄地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 企业地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 企业电话
        /// </summary>
        public string CompanyMobile { get; set; }

        /// <summary>
        /// 开户银行
        /// </summary>
        public string CompanyBank { get; set; }

        /// <summary>
        /// 银行账户
        /// </summary>
        public string BackAccount { get; set; }

        /// <summary>
        /// 经销商开票状态 发票状态：0-无 | 1-待开票 | 2-已开票
        /// </summary>
        public int AgentStatus { get; set; }

        /// <summary>
        /// 平台开票状态
        /// </summary>
        public int PlatformStatus { get; set; }

    }
}
