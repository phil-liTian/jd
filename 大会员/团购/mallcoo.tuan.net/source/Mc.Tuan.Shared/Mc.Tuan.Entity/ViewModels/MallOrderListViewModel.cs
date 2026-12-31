using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    /// <summary>
    /// 查询商场返回列表
    /// </summary>
    public class MallOrderListViewModel
    {
        /// <summary>
        /// 子订单编号
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// <summary>
        /// 用户名
        /// </summary>
        public string NickName { get; set; }
        /// 支付金额
        /// </summary>
        public double ItemCash { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public double ItemScore { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public int OrderStatus { get; set; }
        /// <summary>
        /// <summary>
        /// 现金支付状态
        /// </summary>
        public int CashPayStatus { get; set; }
        /// <summary>
        /// 退款单编号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
    }

}
