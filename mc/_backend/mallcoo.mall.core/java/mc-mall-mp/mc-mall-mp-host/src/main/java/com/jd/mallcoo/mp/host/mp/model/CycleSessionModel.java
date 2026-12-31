package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 多场次循环周期
 */
@Data
@Schema(description = "多场次循环周期")
public class CycleSessionModel {

    /**
     * 周期展示名称
     */
    @JsonProperty("WeekNameList")
    @Schema(description = "周期展示名称")
    private String weekNameList;

    /**
     * 场次ID
     */
    @JsonProperty("SessionID")
    @Schema(description = "场次ID")
    private Long sessionID;

    /**
     * 循环周期
     */
    @JsonProperty("WeekIdList")
    @Schema(description = "循环周期")
    private List<Integer> weekIdList;

    /**
     * 循环周期[1-2-3-4-5-6-7]
     */
    @JsonProperty("WeekIdStr")
    @Schema(description = "循环周期[1-2-3-4-5-6-7]")
    private String weekIdStr;

    /**
     * 场次开始时间
     */
    @JsonProperty("SessionStartTime")
    @Schema(description = "场次开始时间")
    private String sessionStartTime;

    /**
     * 场次结束时间
     */
    @JsonProperty("SessionEndTime")
    @Schema(description = "场次结束时间")
    private String sessionEndTime;

    /**
     * 入场开始时间
     */
    @JsonProperty("EnterStartTime")
    @Schema(description = "入场开始时间")
    private String enterStartTime;

    /**
     * 入场结束时间
     */
    @JsonProperty("EnterEndTime")
    @Schema(description = "入场结束时间")
    private String enterEndTime;

    /**
     * 单场次名额
     */
    @JsonProperty("SingleCount")
    @Schema(description = "单场次名额")
    private Integer singleCount;

    /**
     * 操作名额【正数+，负数减】
     */
    @JsonProperty("OperateSingleCount")
    @Schema(description = "操作名额【正数+，负数减】")
    private Integer operateSingleCount;

    /**
     * 总名额
     */
    @JsonProperty("TotalCount")
    @Schema(description = "总名额")
    private Integer totalCount;

    /**
     * 剩余总名额
     */
    @JsonProperty("TotalRemaindCount")
    @Schema(description = "剩余总名额")
    private Integer totalRemaindCount;

    /**
     * 操作名额【正数+，负数减】
     */
    @JsonProperty("OperateTotalCount")
    @Schema(description = "操作名额【正数+，负数减】")
    private Integer operateTotalCount;

    /**
     * 是否删除
     */
    @JsonProperty("IsDelete")
    @Schema(description = "是否删除")
    private Boolean isDelete;
}
