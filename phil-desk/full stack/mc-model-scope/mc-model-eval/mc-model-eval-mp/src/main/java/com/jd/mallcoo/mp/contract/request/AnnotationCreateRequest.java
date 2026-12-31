package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Positive;

/** 创建任务唯一标注工单请求。 */
@Schema(description = "创建任务唯一标注工单请求")
public class AnnotationCreateRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;
    @NotNull(message = "抽样数量不能为空")
    @Positive(message = "抽样数量必须大于 0")
    @Max(value = 10000, message = "标注样本不能超过 10000 条")
    private Integer sampleCount;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public Integer getSampleCount() { return sampleCount; }
    public void setSampleCount(Integer sampleCount) { this.sampleCount = sampleCount; }
}
