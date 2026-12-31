package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

/**
 * 退款结果通知请求
 */
@Data
public class RefundResultRequest {
    /** 退款单号 */
    private String refundId;
    /** 退款流水号 */
    private String refundOrderId;
    /** 状态 1.待退款 2.已退款 3.已取消 */
    private Integer statues;
}