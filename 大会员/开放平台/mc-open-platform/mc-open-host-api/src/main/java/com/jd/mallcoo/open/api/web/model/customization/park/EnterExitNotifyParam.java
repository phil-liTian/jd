package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 车辆进出通知参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EnterExitNotifyParam {

    /**
     * 预约区域编号
     */
    @JsonProperty("ParkAreaCode")
    private String parkAreaCode;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 时间
     */
    @JsonProperty("Time")
    private String time;
}
