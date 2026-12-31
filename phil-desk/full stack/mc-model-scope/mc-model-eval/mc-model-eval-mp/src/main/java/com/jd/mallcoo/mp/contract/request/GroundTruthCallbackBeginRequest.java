package com.jd.mallcoo.mp.contract.request;

import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

/** 开始分块回流一次标注任务的全部结果。 */
public class GroundTruthCallbackBeginRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;

    @NotBlank(message = "回流请求标识不能为空")
    @Size(max = 128, message = "回流请求标识不能超过 128 个字符")
    private String callbackRequestId;

    @NotNull(message = "回流结果总数不能为空")
    @Positive(message = "回流结果总数必须大于 0")
    @Max(value = 10000, message = "回流结果总数不能超过 10000 条")
    private Long totalCount;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public String getCallbackRequestId() { return callbackRequestId; }
    public void setCallbackRequestId(String callbackRequestId) { this.callbackRequestId = callbackRequestId; }
    public Long getTotalCount() { return totalCount; }
    public void setTotalCount(Long totalCount) { this.totalCount = totalCount; }
}
