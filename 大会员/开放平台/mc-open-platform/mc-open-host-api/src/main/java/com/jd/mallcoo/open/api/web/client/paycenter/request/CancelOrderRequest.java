package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

/**
 * 取消订单请求
 */
@Data
public class CancelOrderRequest {
    /** 订单号 */
    private String orderId;
}