package com.jd.mallcoo.mp.contract.request;

import jakarta.validation.Valid;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

import java.util.List;

/** 追加一批暂存标注结果。 */
public class GroundTruthCallbackAppendRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;

    @NotBlank(message = "回流请求标识不能为空")
    @Size(max = 128, message = "回流请求标识不能超过 128 个字符")
    private String callbackRequestId;

    @Valid
    @NotEmpty(message = "回流结果不能为空")
    @Size(max = 500, message = "单批回流结果不能超过 500 条")
    private List<GroundTruthCallbackItemRequest> items;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public String getCallbackRequestId() { return callbackRequestId; }
    public void setCallbackRequestId(String callbackRequestId) { this.callbackRequestId = callbackRequestId; }
    public List<GroundTruthCallbackItemRequest> getItems() { return items; }
    public void setItems(List<GroundTruthCallbackItemRequest> items) { this.items = items; }
}
