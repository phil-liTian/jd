package com.jd.mallcoo.open.api.web.model.park.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 停车费信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ParkFee {

    /**
     * 车场ID
     */
    private Long parkID;

    /**
     * 车牌号
     */
    private String plateNo;

    /**
     * 应付金额(分)
     */
    private Integer payableAmount;

    /**
     * 入场时间
     */
    private String inTime;

    /**
     * 停车时长(分钟)
     */
    private Integer parkingMinutes;

    /**
     * 详情URL
     */
    private String url;
}
