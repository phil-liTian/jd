package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 导航样式4位置模型
 * 对应C#: NaviStyle4LocModel
 */
@Data
public class NaviStyle4LocModel {

    /**
     * 经度
     */
    @JsonProperty("Longitude")
    private Double longitude;

    /**
     * 纬度
     */
    @JsonProperty("Latitude")
    private Double latitude;
}
