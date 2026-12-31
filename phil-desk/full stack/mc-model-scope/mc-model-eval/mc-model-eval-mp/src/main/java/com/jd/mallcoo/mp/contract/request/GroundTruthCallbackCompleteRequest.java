package com.jd.mallcoo.mp.contract.request;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

/** 完成分块上传并触发后台冻结。 */
public class GroundTruthCallbackCompleteRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;

    @NotBlank(message = "回流请求标识不能为空")
    @Size(max = 128, message = "回流请求标识不能超过 128 个字符")
    private String callbackRequestId;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public String getCallbackRequestId() { return callbackRequestId; }
    public void setCallbackRequestId(String callbackRequestId) { this.callbackRequestId = callbackRequestId; }
}
