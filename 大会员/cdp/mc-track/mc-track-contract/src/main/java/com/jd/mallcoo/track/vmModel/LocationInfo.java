package com.jd.mallcoo.track.vmModel;

import lombok.Data;

/**
 * 地理位置信息模型类，存储经纬度和城市信息。
 */
@Data
public class LocationInfo {

    /**
     * 经度
     */
    private Double longitude;

    /**
     * 纬度
     */
    private Double latitude;

    /**
     * 城市名称
     */
    private String City;
}
