using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 获取支付结果 出参DTO
    /// </summary>
    public class GetPayResultModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 付费会员名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 订单实际支付的总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单实际支付的总积分
        /// </summary>
        public double TotalPoint { get; set; }

        /// <summary>
        /// 支付状态（1：待支付（支付单生成），2：支付中（已请求过支付参数），3：支付成功，其它：支付失败）
        /// </summary>
        public int PayOrderState { get; set; }

        /// <summary>
        /// 购买类别（1：购买，2：续费）
        /// </summary>
        public int BuyCategory { get; set; }

        /// <summary>
        /// 回跳地址
        /// </summary>
        public string RedirectURL { get; set; }
    }
}
