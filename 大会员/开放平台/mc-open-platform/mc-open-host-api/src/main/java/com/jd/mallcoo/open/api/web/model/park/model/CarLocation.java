package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 车辆位置信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CarLocation {

    /**
     * 车场名称
     */
    private String parkName;

    /**
     * 车位号
     */
    private String carLocation;

    /**
     * 入场时间
     */
    private String inTime;
}
