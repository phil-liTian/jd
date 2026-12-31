package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

/**
 * 退款请求
 */
@Data
public class RefundRequest {
    /** 订单号 */
    private String orderId;
    /** 外部退款单号 */
    private String outRefundId;
    /** 退款金额（分） */
    private Integer returnAmount;
    /** 终端号 */
    private String posId;
    /** 收银员 */
    private String cashierId;
    /** 退款方式 1.原路 2.现金 */
    private Integer returnMethod;
    /** 商户号 */
    private String developShopId;
    /** 商场ID */
    private Long mallId;
}