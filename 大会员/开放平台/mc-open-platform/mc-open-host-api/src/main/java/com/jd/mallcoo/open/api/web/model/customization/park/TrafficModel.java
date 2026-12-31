package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 车位信息模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class TrafficModel {

    /**
     * 供应商
     */
    private String supplier;

    /**
     * 空车位数
     */
    private Integer emptyCount;

    /**
     * 总车位数
     */
    private Integer totalCount;

    /**
     * 进场数
     */
    private Integer inCount;

    /**
     * 出场数
     */
    private Integer outCount;
}
