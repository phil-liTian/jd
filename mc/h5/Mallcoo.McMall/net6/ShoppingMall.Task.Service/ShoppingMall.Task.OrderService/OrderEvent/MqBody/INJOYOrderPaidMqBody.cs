using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent.MqBody
{
    /// <summary>
    /// 卓悦订单支付成功消息推送
    /// </summary>
    public class INJOYOrderPaidMqBody
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get;set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal OrderAmount { get;set; }

        /// <summary>
        /// 腾讯广告 标识(卓悦定制)
        /// </summary>
        public string GdtVid { get; set; }

        /// <summary>
        /// 微信openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 微信小程序Appid
        /// </summary>
        public string AppID { get; set; }
    }
}
