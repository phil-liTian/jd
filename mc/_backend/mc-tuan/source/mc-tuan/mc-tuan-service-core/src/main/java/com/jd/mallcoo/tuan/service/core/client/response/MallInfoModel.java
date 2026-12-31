package com.jd.mallcoo.tuan.service.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商城信息模型响应类
 */
@Data
public class MallInfoModel {

    /**
     * 商城ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商城ID")
    private Long mallID;

    /**
     * 商城名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商城名称")
    private String mallName;

    /**
     * 主ID
     */
    @JsonProperty("MainID")
    @Schema(description = "主ID")
    private String mainID;

    /**
     * 商城Logo
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商城Logo")
    private String mallLogo;

    /**
     * 区块列表
     */
    @JsonProperty("BlockList")
    @Schema(description = "区块列表")
    private List<Object> blockList;

    /**
     * 楼层列表
     */
    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<Object> floorList;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 省份
     */
    @JsonProperty("Province")
    @Schema(description = "省份")
    private String province;

    /**
     * 省份ID
     */
    @JsonProperty("ProvinceID")
    @Schema(description = "省份ID")
    private Long provinceID;

    /**
     * 城市
     */
    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    /**
     * 城市ID
     */
    @JsonProperty("CityID")
    @Schema(description = "城市ID")
    private Long cityID;

    /**
     * 区县
     */
    @JsonProperty("District")
    @Schema(description = "区县")
    private String district;

    /**
     * 区县ID
     */
    @JsonProperty("DistrictID")
    @Schema(description = "区县ID")
    private Long districtID;

    /**
     * 电话
     */
    @JsonProperty("Telphone")
    @Schema(description = "电话")
    private String telphone;

    /**
     * 排序
     */
    @JsonProperty("Rank")
    @Schema(description = "排序")
    private Integer rank;

    /**
     * 是否有地图路线
     */
    @JsonProperty("IsHaveMapRoute")
    @Schema(description = "是否有地图路线")
    private Boolean isHaveMapRoute;

    /**
     * 是否支持Web导航
     */
    @JsonProperty("IsSupWebNavi")
    @Schema(description = "是否支持Web导航")
    private Boolean isSupWebNavi;

    /**
     * 位置信息
     */
    @JsonProperty("Location")
    @Schema(description = "位置信息")
    private Object location;

    /**
     * 是否支持地图
     */
    @JsonProperty("IsSupMap")
    @Schema(description = "是否支持地图")
    private Boolean isSupMap;

    /**
     * 地图版本
     */
    @JsonProperty("MapVersion")
    @Schema(description = "地图版本")
    private String mapVersion;

    /**
     * 是否支持导航
     */
    @JsonProperty("IsSupNavi")
    @Schema(description = "是否支持导航")
    private Boolean isSupNavi;

    /**
     * 导航版本
     */
    @JsonProperty("NaviVersion")
    @Schema(description = "导航版本")
    private String naviVersion;

    /**
     * 是否支持定位
     */
    @JsonProperty("IsSupLocation")
    @Schema(description = "是否支持定位")
    private Boolean isSupLocation;

    /**
     * 定位版本
     */
    @JsonProperty("LocationVersion")
    @Schema(description = "定位版本")
    private String locationVersion;

    /**
     * 是否为集团
     */
    @JsonProperty("IsGroup")
    @Schema(description = "是否为集团")
    private Boolean isGroup;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 创建者ID
     */
    @JsonProperty("CreatorID")
    @Schema(description = "创建者ID")
    private Long creatorID;

    /**
     * 创建者
     */
    @JsonProperty("Creator")
    @Schema(description = "创建者")
    private String creator;
}