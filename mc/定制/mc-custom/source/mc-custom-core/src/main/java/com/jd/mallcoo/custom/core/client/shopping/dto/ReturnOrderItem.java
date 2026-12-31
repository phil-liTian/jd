package com.jd.mallcoo.custom.core.client.shopping.dto;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

public class ReturnOrderItem {
    //
    // 摘要:
    //     自增主键
    public Long ID ;

    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     商户ID
    public Long ShopID ;

    //
    // 摘要:
    //     订单ID
    public Long OrderID ;

    //
    // 摘要:
    //     订单明细ID
    public Long OrderDetailID ;

    //
    // 摘要:
    //     退单订单明细ID
    public Long ReturnOrderDetailID ;

    //
    // 摘要:
    //     退款单号
    public String RefundNo ;

    //
    // 摘要:
    //     第三方退款单号
    public String TransactionId ;

    //
    // 摘要:
    //     UID
    public Long UID ;

    //
    // 摘要:
    //     订单编号
    public String OrderNo ;

    //
    // 摘要:
    //     退款金额
    public Double ReturnAmount ;

    //
    // 摘要:
    //     退还积分
    public Double ReturnBonus ;

    //
    // 摘要:
    //     申请退款时间
    public String ApplyReturnTime ;

    //
    // 摘要:
    //     审核退款时间
    public String CheckReturnTime ;

    //
    // 摘要:
    //     用户退货时间
    public String UserDeliveryTime ;

    //
    // 摘要:
    //     退款完成时间
    public String ReturnedTime ;
    public LocalDateTime getReturnedTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(ReturnedTime.replaceAll("T", " ").replaceAll("/","-"), "");
    }

    //
    // 摘要:
    //     用户取消退款时间
    public String UserCancelTime ;

    //
    // 摘要:
    //     退单状态
    public Integer ReturnOrderStatus ;
    /**
     * 支付方式
     */
    public Integer PayType;


    /**
     * 退款说明
     */
    public String ReturnNote;

    /**
     * 退款原因
     */
    public String ReturnReason;
}
