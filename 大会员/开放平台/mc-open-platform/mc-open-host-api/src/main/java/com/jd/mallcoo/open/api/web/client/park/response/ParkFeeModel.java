package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 停车费模型
 */
@Data
public class ParkFeeModel {
    private String plateNo;
    private String inTime;
    private Integer parkingMinutes;
    private Integer totalFee;
    private Integer paidFee;
    private Integer discountFee;
    private Integer needPayFee;
}