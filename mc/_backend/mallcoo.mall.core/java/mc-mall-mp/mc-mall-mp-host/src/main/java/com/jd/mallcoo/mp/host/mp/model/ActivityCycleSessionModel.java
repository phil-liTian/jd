package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 多场次 周期循环
 */
@Data
@Schema(description = "多场次 周期循环")
public class ActivityCycleSessionModel {

    /**
     * 周期【用于删除数据】
     */
    @JsonProperty("ActivityCycleID")
    @Schema(description = "周期【用于删除数据】")
    private String activityCycleID;

    /**
     * 周集合
     */
    @JsonProperty("WeekList")
    @Schema(description = "周集合")
    private List<Integer> weekList;

    /**
     * 周展示循环周期[1-2-3-4-5-6-7]
     */
    @JsonProperty("WeekIdStr")
    @Schema(description = "周展示循环周期[1-2-3-4-5-6-7]")
    private String weekIdStr;

    /**
     * 循环场次ID
     */
    @JsonProperty("SessionID")
    @Schema(description = "循环场次ID")
    private Long sessionID;

    /**
     * 场次时间
     */
    @JsonProperty("SessionTime")
    @Schema(description = "场次时间")
    private String sessionTime;

    /**
     * 入场开始时间
     */
    @JsonProperty("EnterTime")
    @Schema(description = "入场开始时间")
    private String enterTime;

    /**
     * 单场次名额
     */
    @JsonProperty("SingleCount")
    @Schema(description = "单场次名额")
    private Integer singleCount;

    /**
     * 单场次操作名额
     */
    @JsonProperty("SingleOperateCount")
    @Schema(description = "单场次操作名额")
    private Integer singleOperateCount = 0;

    /**
     * 场次总名额
     */
    @JsonProperty("CycleTotalCount")
    @Schema(description = "场次总名额")
    private Integer cycleTotalCount;

    /**
     * 总名额操作名额
     */
    @JsonProperty("CycleOperateTotalCount")
    @Schema(description = "总名额操作名额")
    private Integer cycleOperateTotalCount = 0;

    /**
     * 剩余总名额
     */
    @JsonProperty("CycleRemainCount")
    @Schema(description = "剩余总名额")
    private Integer cycleRemainCount;

    /**
     * 使用后剩余
     */
    @JsonProperty("UseRemaindCount")
    @Schema(description = "使用后剩余")
    private Integer useRemaindCount;

    /**
     * 当前分配后未使用名额
     */
    @JsonProperty("NotUseCount")
    @Schema(description = "当前分配后未使用名额")
    private Integer notUseCount;

    /**
     * 是否已删除
     */
    @JsonProperty("IsDel")
    @Schema(description = "是否已删除")
    private Boolean isDel;
}
