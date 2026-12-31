package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 运营管理入参
 */
@Data
@Schema(description = "运营请求")
public class OperationRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 购买的产品
     */
    @JsonProperty("Product")
    @Schema(description = "购买的产品")
    private List<Long> product;

    /**
     * 签约区域ID
     */
    @JsonProperty("SignAreaID")
    @Schema(description = "签约区域ID")
    private Long signAreaID;

    /**
     * 运营区域
     */
    @JsonProperty("AreaID")
    @Schema(description = "运营区域")
    private Long areaID;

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
     * 流失情况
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
