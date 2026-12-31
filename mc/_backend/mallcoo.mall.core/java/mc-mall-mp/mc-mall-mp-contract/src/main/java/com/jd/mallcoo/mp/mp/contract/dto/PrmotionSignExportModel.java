package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 导出报名记录条件Model
 */
@Data
@Schema(description = "导出报名记录条件Model")
public class PrmotionSignExportModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 活动优惠ID
     */
    @JsonProperty("PromotionID")
    @Schema(description = "活动优惠ID")
    private Long promotionID;

    /**
     * 报名开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "报名开始时间")
    private LocalDateTime startTime;

    /**
     * 报名结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "报名结束时间")
    private LocalDateTime endTime;

    /**
     * 场次开始时间
     */
    @JsonProperty("SessionStartTime")
    @Schema(description = "场次开始时间")
    private LocalDateTime sessionStartTime;

    /**
     * 报名结束时间
     */
    @JsonProperty("SessionEndTime")
    @Schema(description = "报名结束时间")
    private LocalDateTime sessionEndTime;

    /**
     * 报名审核状态
     * <p>枚举类型: AuditStatus</p>
     */
    @JsonProperty("AuditStatus")
    @Schema(description = "报名审核状态")
    private Integer auditStatus;

    /**
     * 报名券是否已核销
     */
    @JsonProperty("IsConsumed")
    @Schema(description = "报名券是否已核销")
    private Boolean isConsumed;

    /**
     * 是否需要审核状态
     */
    @JsonProperty("IsAudit")
    @Schema(description = "是否需要审核状态")
    private boolean isAudit;

    /**
     * 排序字段 (_id[默认])
     */
    @JsonProperty("SF")
    @Schema(description = "排序字段 (_id[默认])")
    private String sf;

    /**
     * 排序方式 desc(倒序)[默认] asc(正序)
     */
    @JsonProperty("SD")
    @Schema(description = "排序方式 desc(倒序)[默认] asc(正序)")
    private String sd;

    /**
     * 是否只查询正常数据
     */
    @JsonProperty("IsNormal")
    @Schema(description = "是否只查询正常数据")
    private Boolean isNormal;
}
