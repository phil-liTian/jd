using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    public class VopCallBackRequest
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 消息时间
        /// </summary>
        public string time { get; set; }

        /// <summary>
        /// 消息类型：
        ///1、商城订单回调（12：发货 14：支付失败 18：订单等待确认收货 31：订单完成）
        ///2、退款完成回调（109：退款）
        ///3、商品回调（2：商品价格变更 4：商品上下架变更 16：商品信息变更 6：商品添加、删除）
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 回调内容
        /// </summary>
        public VopCallBackResult result { get; set; }
    }

    public class VopCallBackResult
    {
        public string skuId { get; set; }

        public int state { get; set; }

        public string orderNo { get; set; }

        public int refundType { get; set; }

        public string serviceId { get; set; }
    }
}
