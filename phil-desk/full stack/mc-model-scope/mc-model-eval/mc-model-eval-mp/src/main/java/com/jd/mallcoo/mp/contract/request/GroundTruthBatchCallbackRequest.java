package com.jd.mallcoo.mp.contract.request;

import jakarta.validation.Valid;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

import java.util.List;

/** 标注系统一次性批量回流任务全部标注结果。 */
public class GroundTruthBatchCallbackRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;

    @Valid
    @NotEmpty(message = "回流结果不能为空")
    @Size(max = 10000, message = "单次回流结果不能超过 10000 条")
    private List<GroundTruthCallbackItemRequest> items;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public List<GroundTruthCallbackItemRequest> getItems() { return items; }
    public void setItems(List<GroundTruthCallbackItemRequest> items) { this.items = items; }
}
