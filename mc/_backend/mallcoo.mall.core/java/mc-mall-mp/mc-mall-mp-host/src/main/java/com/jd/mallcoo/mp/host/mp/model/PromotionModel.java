package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 促销活动模型
 */
@Data
@Schema(description = "促销活动模型")
public class PromotionModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private String id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 活动/优惠 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "活动/优惠 开始时间")
    private LocalDateTime startTime;

    /**
     * 活动/优惠 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "活动/优惠 结束时间")
    private LocalDateTime endTime;

    /**
     * 展示开始时间
     */
    @JsonProperty("ShowStartTime")
    @Schema(description = "展示开始时间")
    private LocalDateTime showStartTime;

    /**
     * 展示结束时间
     */
    @JsonProperty("ShowEndTime")
    @Schema(description = "展示结束时间")
    private LocalDateTime showEndTime;

    /**
     * 是否需要报名(活动字段)
     */
    @JsonProperty("IsNeedSign")
    @Schema(description = "是否需要报名")
    private Boolean isNeedSign;

    /**
     * 状态 1|启用 0|禁用 -1|删除
     *
     * <p>枚举类型: Status</p>
     * <p>枚举值: 1-启用, 0-禁用, -1-删除</p>
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;
}
