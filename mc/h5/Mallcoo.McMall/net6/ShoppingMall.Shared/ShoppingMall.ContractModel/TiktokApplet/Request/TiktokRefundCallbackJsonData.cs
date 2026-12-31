using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 抖音退款扩展点 json实体
    /// </summary>
    public class TiktokRefundCallbackJsonData
    {
        /// <summary>
        /// 小程序的 appid
        /// </summary>
        public string app_id { get; set; }

        /// <summary>
        /// 用户 openid
        /// </summary>
        public string open_id { get; set; }

        /// <summary>
        /// 抖音开平侧退款单号
        /// </summary>
        public string refund_id { get; set; }

        /// <summary>
        /// 抖音开平侧订单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 开发者侧订单号
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        /// 退款总金额，单位分
        /// </summary>
        public long refund_total_amount { get; set; }

        /// <summary>
        /// 是否需要退款审核
        /// 1：需要退款审核
        /// 2：不需要退款审核
        /// 不需要退款审核，则无需再调用退款审核结果同步接口
        /// </summary>
        public int need_refund_audit { get; set; }

        /// <summary>
        /// 退款审核的最后期限，超过该期限无需商家审核，自动退款，13 位时间戳，单位毫秒 通常是3天(从退款发起时间开始算)
        /// </summary>
        public long refund_audit_deadline { get; set; }

        /// <summary>
        /// 退款创建时间，13 位时间戳，单位毫秒
        /// </summary>
        public long create_refund_time { get; set; }

        /// <summary>
        /// 退款来源：
        /// 1：用户发起退款
        /// 3：过期自动退
        /// 4:   抖音客服退款
        /// 5：预约失败自动退款
        /// </summary>
        public int refund_source { get; set; }

        /// <summary>
        /// cp 自定义字段，不支持二进制，长度 <= 2048byte
        /// </summary>
        public string cp_extra { get; set; }

        /// <summary>
        /// 退款原因，退款原因有多个
        /// </summary>
        public List<string> refund_reason { get; set; }

        /// <summary>
        /// 退款补充说明
        /// </summary>
        public string refund_description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public RefundItemDetail refund_item_detail { get; set; }
    }


   /// <summary>
   /// 透传字段
   /// </summary>
    public class CpExtra { 
    
        /// <summary>
        /// 猫酷退单单号
        /// </summary>
        public string refund_no { get; set; }
    }

    /// <summary>
    /// 退款商品单信息
    /// </summary>
    public class RefundItemDetail {
        /// <summary>
        /// 用户需要退款多少个商品单
        /// </summary>
        public long item_order_quantity { get; set; }

        /// <summary>
        /// 本次退款的商品单列表
        /// </summary>
        public List<ItemOrderDetail> item_order_detail { get; set; }
    }

    /// <summary>
    /// 本次退款的商品单列表
    /// </summary>
    public class ItemOrderDetail {
        /// <summary>
        /// 抖音开平侧商品单号，商品单号在预下单接口同步给了开发者
        /// </summary>
        public string item_order_id { get; set; }

        /// <summary>
        /// 该商品单退款金额
        /// </summary>
        public int refund_amount { get; set; }
    }
}
