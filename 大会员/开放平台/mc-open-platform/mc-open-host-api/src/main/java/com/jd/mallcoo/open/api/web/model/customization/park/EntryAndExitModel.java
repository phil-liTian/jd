package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.Date;

/**
 * 车辆进出场明细
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EntryAndExitModel {

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 进场时间
     */
    @JsonProperty("EntryTime")
    private Date entryTime;

    /**
     * 出场时间
     */
    @JsonProperty("ExitTime")
    private Date exitTime;

    /**
     * 停留时间（分钟）
     */
    @JsonProperty("StayMinutes")
    private Integer stayMinutes;

    /**
     * 费用
     */
    @JsonProperty("Fee")
    private Double fee;

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    private Integer payType;
}
