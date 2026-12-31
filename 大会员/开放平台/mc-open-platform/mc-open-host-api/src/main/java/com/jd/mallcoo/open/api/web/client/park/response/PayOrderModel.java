package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 缴费订单模型
 */
@Data
public class PayOrderModel {
    private String orderNo;
    private String tradeNo;
    private Integer status;
}