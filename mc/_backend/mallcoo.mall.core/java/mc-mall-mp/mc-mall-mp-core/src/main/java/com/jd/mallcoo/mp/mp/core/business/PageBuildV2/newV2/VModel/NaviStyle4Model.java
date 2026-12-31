package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import java.util.List;

/**
 * 导航样式4模型
 * 样式4存储的数据Model
 * 对应C#: NaviStyle4Model
 */
@Data
public class NaviStyle4Model {

    /**
     * 城市
     */
    @JsonProperty("City")
    private String city;

    /**
     * 商场信息
     */
    @JsonProperty("Mall")
    private List<NaviStyle4MallModel> mall;
}

/**
 * 存储的商场数据
 * 对应C#: NaviStyle4MallModel
 */
@Data
class NaviStyle4MallModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    private int mallId;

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
     * 商场地址
     */
    @JsonProperty("MallAddress")
    private String mallAddress;
}

/**
 * 经纬度
 * 对应C#: NaviStyle4LocModel
 */
@Data
class NaviStyle4LocModel {

    /**
     * 经度
     */
    @JsonProperty("Longitude")
    private double longitude;

    /**
     * 纬度
     */
    @JsonProperty("Latitude")
    private double latitude;
}
