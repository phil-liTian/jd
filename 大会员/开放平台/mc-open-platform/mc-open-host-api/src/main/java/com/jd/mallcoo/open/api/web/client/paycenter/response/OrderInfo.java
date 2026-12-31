package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 订单信息
 */
@Data
public class OrderInfo {
    /** 订单号 */
    private String orderId;
    /** 创建时间 */
    private Date creatTime;
    /** 订单金额（分） */
    private Integer amount;
    /** 总优惠金额（分） */
    private Integer totalDiscount;
    /** 优惠券信息 */
    private List<Coupon> coupons;
    /** 商户号 */
    private String developShopId;
    /** 终端号 */
    private String postId;
    /** 会员卡号 */
    private String mallCardNo;
    /** 应付金额（分） */
    private Integer payableAmount;
    /** 支付状态 */
    private Integer statues;
    /** 外部订单号 */
    private String posOrderId;
    /** 支付金额（分） */
    private Integer paymentAmount;
    /** 支付时间 */
    private Date payTime;
    /** 支付方式 */
    private Integer payType;
    /** 支付渠道 */
    private Integer payMethod;
    /** 交易流水号 */
    private String tradeSerialNo;
    /** 收银员 */
    private String cashierId;
}