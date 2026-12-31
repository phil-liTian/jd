package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 车辆入场参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EnterInfoParam {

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
     * 入场时间 (格式: yyyy-MM-dd HH:mm:ss)
     */
    @JsonProperty("InTime")
    private String inTime;

    /**
     * 交易ID
     */
    @JsonProperty("TradeID")
    private String tradeID;

    /**
     * 入场属性1
     */
    @JsonProperty("InAttr1")
    private String inAttr1;

    /**
     * 品牌
     */
    @JsonProperty("Brand")
    private String brand;
}
