package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 运营高级查询请求
 */
@Data
@Schema(description = "运营高级查询请求")
public class OperationSeniorRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 城市
     */
    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    /**
     * 是否上线
     */
    @JsonProperty("IsOnline")
    @Schema(description = "是否上线")
    private Boolean isOnline;

    /**
     * 商场状态
     */
    @JsonProperty("MallStatus")
    @Schema(description = "商场状态")
    private Integer mallStatus;

    /**
     * 关键词
     */
    @JsonProperty("Keywords")
    @Schema(description = "关键词")
    private String keywords;

    /**
     * 维保状态
     */
    @JsonProperty("MaintenanceStatus")
    @Schema(description = "维保状态")
    private Integer maintenanceStatus;

    /**
     * 维保是否紧急延期
     */
    @JsonProperty("MaintenanceIsEmergencyDelay")
    @Schema(description = "维保是否紧急延期")
    private Boolean maintenanceIsEmergencyDelay;

    /**
     * 维保区域ID
     */
    @JsonProperty("MaintenanceAreaID")
    @Schema(description = "维保区域ID")
    private Long maintenanceAreaID;

    /**
     * 维保续费情况
     */
    @JsonProperty("MaintenanceRenewal")
    @Schema(description = "维保续费情况")
    private String maintenanceRenewal;

    /**
     * 维保到期时间-开始
     */
    @JsonProperty("MaintenanceStartTime")
    @Schema(description = "维保到期时间-开始")
    private LocalDateTime maintenanceStartTime;

    /**
     * 维保到期时间-结束
     */
    @JsonProperty("MaintenanceEndTime")
    @Schema(description = "维保到期时间-结束")
    private LocalDateTime maintenanceEndTime;

    /**
     * 维保系统上线时间-开始
     */
    @JsonProperty("MaintenanceOnlineStartTime")
    @Schema(description = "维保系统上线时间-开始")
    private LocalDateTime maintenanceOnlineStartTime;

    /**
     * 维保系统上线时间-结束
     */
    @JsonProperty("MaintenanceOnlineEndTime")
    @Schema(description = "维保系统上线时间-结束")
    private LocalDateTime maintenanceOnlineEndTime;

    /**
     * 购买的产品
     */
    @JsonProperty("Product")
    @Schema(description = "购买的产品")
    private List<Long> product;

    /**
     * 运营区域
     */
    @JsonProperty("AreaID")
    @Schema(description = "运营区域")
    private Long areaID;

    /**
     * 城市片区
     */
    @JsonProperty("CityAreaID")
    @Schema(description = "城市片区")
    private Long cityAreaID;

    /**
     * 服务停用时间-开始
     */
    @JsonProperty("StopStartTime")
    @Schema(description = "服务停用时间-开始")
    private LocalDateTime stopStartTime;

    /**
     * 服务停用时间-结束
     */
    @JsonProperty("StopEndTime")
    @Schema(description = "服务停用时间-结束")
    private LocalDateTime stopEndTime;

    /**
     * 项目分级ID
     */
    @JsonProperty("ProjectTypeID")
    @Schema(description = "项目分级ID")
    private Long projectTypeID;

    /**
     * 项目能级ID
     */
    @JsonProperty("ProjectLevelID")
    @Schema(description = "项目能级ID")
    private Long projectLevelID;

    /**
     * 流失情况
     */
    @JsonProperty("Loss")
    @Schema(description = "流失情况")
    private Long loss;

    /**
     * 方法
     */
    @JsonProperty("StrFunc")
    @Schema(description = "方法")
    private String strFunc;

    /**
     * 第几页
     */
    @JsonProperty("PageIndex")
    @Schema(description = "第几页")
    private Integer pageIndex = 1;

    /**
     * 每页数据
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页数据")
    private Integer pageSize = 10;
}
