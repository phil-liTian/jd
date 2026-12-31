package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 导航样式4商场模型V2
 * 对应C#: NaviStyle4MallModelV2
 */
@Data
public class NaviStyle4MallModelV2 {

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
}
