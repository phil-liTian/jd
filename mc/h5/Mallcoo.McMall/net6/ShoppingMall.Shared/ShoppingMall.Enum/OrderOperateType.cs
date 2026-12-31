
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum OrderOperateType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None =0,

        //创建订单
        /// <summary>
        /// 创建猫酷订单
        /// </summary>
        [Description("创建猫酷订单")]
        Order_Create = 1,
        /// <summary>
        /// 创建第三方订单
        /// </summary>
        [Description("创建第三方订单")]
        Order_Create_3tp = 2,

        //取消订单
        /// <summary>
        /// 取消猫酷订单
        /// </summary>
        [Description("取消猫酷订单")]
        Order_Cancel = 3,
        /// <summary>
        /// 取消第三方订单
        /// </summary>
        [Description("取消第三方订单")]
        Order_Cancel_3tp = 4,

        //创建支付单
        /// <summary>
        /// 创建猫酷支付单
        /// </summary>
        [Description("创建猫酷支付单")]
        PayOrder_Create = 5,
        /// <summary>
        /// 创建第三方支付单
        /// </summary>
        [Description("创建第三方支付单")]
        PayOrder_Create_3tp = 6,

        //支付成功后
        /// <summary>
        /// 支付中心支付
        /// </summary>
        [Description("支付中心支付")]
        Order_Pay = 7,
        /// <summary>
        /// 支付第三方订单
        /// </summary>
        [Description("支付第三方订单")]
        Order_Pay_3tp = 8,

        //受理
        /// <summary>
        /// 猫酷订单受理
        /// </summary>
        [Description("猫酷订单受理")]
        Order_Accept = 9,
        /// <summary>
        /// 第三方订单受理
        /// </summary>
        [Description("第三方订单受理")]
        Order_Accept_3tp = 10,

        //发货
        /// <summary>
        /// 猫酷订单后台发货
        /// </summary>
        [Description("猫酷订单后台发货")]
        Order_Send = 11,
        /// <summary>
        /// 第三方订单发货
        /// </summary>
        [Description("第三方订单发货")]
        Order_Send_3tp = 12,

        //确认收货
        /// <summary>
        /// 用户确认收货
        /// </summary>
        [Description("用户确认收货")]
        Order_Recieve = 13,

        //创建退款单
        /// <summary>
        /// 创建猫酷退款单
        /// </summary>
        [Description("创建猫酷退款单")]
        Refund_Create = 14,
        /// <summary>
        /// 创建第三方退款单
        /// </summary>
        [Description("创建第三方退款单")]
        Refund_Create_3tp = 15,

        //取消退款-用户C端
        /// <summary>
        /// 取消猫酷退款单
        /// </summary>
        [Description("取消猫酷退款单")]
        Refund_Cancel = 16,
        /// <summary>
        /// 取消第三方退款单
        /// </summary>
        [Description("取消第三方退款单")]
        Refund_Cancel_3tp = 17,
        
        //驳回退款-后台操作
        /// <summary>
        /// 驳回猫酷退款单
        /// </summary>
        [Description("驳回猫酷退款单")]
        Refund_Reject = 18,
        /// <summary>
        /// 驳回第三方退款单
        /// </summary>
        [Description("驳回第三方退款单")]
        Refund_Reject_3tp = 19,

        //退款支付
        /// <summary>
        /// 支付中心退款
        /// </summary>
        [Description("支付中心退款")]
        Refund_Pay = 20,
        /// <summary>
        /// 第三方退款
        /// </summary>
        [Description("第三方退款")]
        Refund_Pay_3tp = 21,

        /// <summary>
        /// 退还猫酷库存
        /// </summary>
        [Description("退还猫酷库存")]
        Return_StoreCount = 22,
        /// <summary>
        /// 退还猫酷积分
        /// </summary>
        [Description("退还猫酷积分")]
        Return_Bonus = 23,

        /// <summary>
        /// 重置审核通过
        /// </summary>
        [Description("重置审核通过")]
        ApproveReset = 24,

        /// <summary>
        /// 修改订单收货地址
        /// </summary>
        [Description("修改订单收货地址")]
        UpdateAddress = 25,

        /// <summary>
        /// 抖音退款
        /// </summary>
        [Description("抖音退款")]
        Refund_Pay_Tiktok = 26,
    }
}
