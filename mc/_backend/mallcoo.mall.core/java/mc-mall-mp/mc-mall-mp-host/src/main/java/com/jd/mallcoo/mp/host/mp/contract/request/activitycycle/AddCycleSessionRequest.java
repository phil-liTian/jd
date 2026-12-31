package com.jd.mallcoo.mp.host.mp.contract.request.activitycycle;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.host.mp.model.ActivityCycleSessionModelList;
import com.jd.mallcoo.mp.host.mp.model.CycleSessionModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 添加循环周期场次请求
 */
@Data
@Schema(description = "添加循环周期场次请求")
public class AddCycleSessionRequest {

    /**
     * 周期场次模型
     */
    @JsonProperty("cycleSessionModel")
    @Schema(description = "周期场次模型")
    private CycleSessionModel cycleSessionModel;

    /**
     * 周期场次列表
     */
    @JsonProperty("cycleSessionItems")
    @Schema(description = "周期场次列表")
    private List<ActivityCycleSessionModelList> cycleSessionItems;
}
