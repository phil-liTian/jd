package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 车辆出场参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ExitInfoParam {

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
     * 出场时间 (格式: yyyy-MM-dd HH:mm:ss)
     */
    @JsonProperty("OutTime")
    private String outTime;

    /**
     * 交易ID
     */
    @JsonProperty("TradeID")
    private String tradeID;

    /**
     * 出场属性1
     */
    @JsonProperty("OutAttr1")
    private String outAttr1;

    /**
     * 品牌
     */
    @JsonProperty("Brand")
    private String brand;
}
