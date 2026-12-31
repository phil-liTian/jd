package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 缴费代扣请求
 */
@Data
public class PayOrderRequest {
    private Long mallID;
    private String parkCode;
    private String plateNo;
    private String outOrderNo;
    private Integer parkingMinutes;
    private Integer parkingTotalFee;
    private Integer parkingFee;
    private Integer paidAmount;
    private Integer carType;
}