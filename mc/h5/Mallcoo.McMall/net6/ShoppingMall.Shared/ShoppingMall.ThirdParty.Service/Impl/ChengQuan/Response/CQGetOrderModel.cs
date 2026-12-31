using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response
{
    /// <summary>
    /// 获取订单详情
    /// </summary>
    public class CQGetOrderModel
    {
        /// <summary>
        /// 商户账号
        /// </summary>
        public string app_id { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 充值账号
        /// </summary>
        public string recharge_number { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string start_time { get; set; }

        /// <summary>
        /// 订单完成时间，如果订单为充值中该时间和创建时间相同，如果成功或者失败该时间为订单完成时间。
        /// </summary>
        public string end_time { get; set; }

        /// <summary>
        /// 订单状态，详见直充订单状态码说明
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// 扣款金额(单位：元)，保留小数点后四位
        /// </summary>
        public decimal consume_amount { get; set; }
    }
}
