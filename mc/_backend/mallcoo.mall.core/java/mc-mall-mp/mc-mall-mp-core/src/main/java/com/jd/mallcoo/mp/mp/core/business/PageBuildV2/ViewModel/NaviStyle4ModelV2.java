package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 导航样式4模型V2
 * 对应C#: NaviStyle4ModelV2
 */
@Data
public class NaviStyle4ModelV2 {

    /**
     * 城市
     */
    @JsonProperty("City")
    private String city;

    /**
     * 商场信息
     */
    @JsonProperty("Mall")
    private List<NaviStyle4MallModelV2> mall;
}
