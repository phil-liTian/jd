package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 订单查询模型
 */
@Data
public class OrderQueryModel {
    private String orderNo;
    private String plateNo;
    private String inTime;
    private String outTime;
    private Integer parkingMinutes;
    private Integer totalFee;
    private Integer paidFee;
    private Integer status;
}