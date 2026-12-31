package com.jd.mallcoo.open.api.web.model.park.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 缴费代扣参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PayOrderParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 订单编号
     */
    @JsonProperty("OutOrderNo")
    private String outOrderNo;

    /**
     * 停车时长(分钟)
     */
    @JsonProperty("ParkingMinutes")
    private String parkingMinutes;

    /**
     * 停车总费用(分)
     */
    @JsonProperty("ParkingTotalFee")
    private String parkingTotalFee;

    /**
     * 本次应付费用(分)
     */
    @JsonProperty("ParkingFee")
    private String parkingFee;

    /**
     * 已经支付费用(分)
     */
    @JsonProperty("PaidAmount")
    private String paidAmount;

    /**
     * 车辆类型
     */
    @JsonProperty("CarType")
    private Integer carType;
}
