package com.jd.mallcoo.mp.host.mp.contract.response.activitycycle;

import com.jd.mallcoo.mp.host.mp.model.ActivityCycleSessionModelList;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 修改单个场次数据响应
 */
@Data
@Schema(description = "修改单个场次数据响应")
public class EditSingleCycleSessionResponse {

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
