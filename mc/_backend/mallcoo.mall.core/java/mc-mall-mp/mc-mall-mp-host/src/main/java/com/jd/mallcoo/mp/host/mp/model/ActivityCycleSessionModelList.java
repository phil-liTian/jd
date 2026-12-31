package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 多场次 周期循环展示集合
 */
@Data
@Schema(description = "多场次 周期循环展示集合")
public class ActivityCycleSessionModelList {

    /**
     * 用于修改、删除使用
     */
    @JsonProperty("CycleActID")
    @Schema(description = "用于修改、删除使用")
    private String cycleActID;

    /**
     * 周期展示名称
     */
    @JsonProperty("WeekNameList")
    @Schema(description = "周期展示名称")
    private String weekNameList;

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
     * 是否删除
     */
    @JsonProperty("IsDel")
    @Schema(description = "是否删除")
    private Boolean isDel = false;

    /**
     * 多场次 周期循环展示集合
     */
    @JsonProperty("SessionList")
    @Schema(description = "多场次 周期循环展示集合")
    private List<ActivityCycleSessionModel> sessionList;

    public ActivityCycleSessionModelList() {
        sessionList = new java.util.ArrayList<>();
    }
}
