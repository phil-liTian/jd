package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 订单查询请求
 */
@Data
public class OrderQueryRequest {
    private Long mallID;
    private String orderTradeNo;
}