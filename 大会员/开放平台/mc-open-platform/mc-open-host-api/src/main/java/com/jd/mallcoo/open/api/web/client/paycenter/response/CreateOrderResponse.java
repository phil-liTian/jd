package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.Date;

/**
 * 创建订单响应
 */
@Data
public class CreateOrderResponse {
    /** 订单号 */
    private String orderId;
    /** 订单创建时间 */
    private Date createTime;
}