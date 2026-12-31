package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 导航样式4商场模型
 * 对应C#: NaviStyle4MallModel
 */
@Data
public class NaviStyle4MallModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    private Integer mallId;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 坐标
     */
    @JsonProperty("Location")
    private NaviStyle4LocModel location;

    /**
     * 详细地址【市区+详细】
     */
    @JsonProperty("MallAddress")
    private String mallAddress;
}
