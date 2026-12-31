package com.jd.mallcoo.mp.host.mp.contract.response.activitycycle;

import com.jd.mallcoo.mp.host.mp.model.ActivityCycleSessionModelList;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 添加循环周期场次响应
 */
@Data
@Schema(description = "添加循环周期场次响应")
public class AddCycleSessionResponse {

    /**
     * 周期场次列表
     */
    @Schema(description = "周期场次列表")
    private List<ActivityCycleSessionModelList> cycleItems;

    /**
     * 总名额
     */
    @Schema(description = "总名额")
    private Integer totalCount;

    /**
     * 数据列表
     */
    @Schema(description = "数据列表")
    private List<ActivityCycleSessionModelList> data;
}
