package com.jd.mallcoo.cardvoucher.contract.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 商户与活动关联信息
 * 对应 C#: Mc.Mall.Entity.ShopActivity
 * 数据库: SP_Mall.ShopActivity
 */
@Data
@Schema(description = "商户与活动关联信息")
public class ShopActivity {

    /**
     * 主键ID
     */
    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private String id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 商家ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商家ID")
    private Long shopID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmID;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private LocalDateTime endTime;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
