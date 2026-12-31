package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.Date;

/**
 * 车场流量参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class TrafficParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 发送时间
     */
    @JsonProperty("SendTime")
    private Date sendTime;

    /**
     * 空车位数
     */
    @JsonProperty("EmptyCount")
    private Integer emptyCount;

    /**
     * 进场数
     */
    @JsonProperty("InCount")
    private Integer inCount;

    /**
     * 出场数
     */
    @JsonProperty("OutCount")
    private Integer outCount;
}
