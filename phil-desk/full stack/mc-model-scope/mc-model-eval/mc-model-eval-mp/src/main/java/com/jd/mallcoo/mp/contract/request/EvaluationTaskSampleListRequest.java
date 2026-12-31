package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.InferenceStatusEnum;
import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/** 任务样本分页请求。 */
@Schema(description = "任务样本分页请求")
public class EvaluationTaskSampleListRequest extends BasePageRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;
    private InferenceStatusEnum inferenceStatus;
    private AnnotationSampleStatusEnum annotationStatus;
    private Boolean hasModelDiff;
    @Positive(message = "候选模型 badcase 字段编码必须大于 0")
    private Integer candidateBadcaseFieldCode;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public InferenceStatusEnum getInferenceStatus() { return inferenceStatus; }
    public void setInferenceStatus(InferenceStatusEnum inferenceStatus) { this.inferenceStatus = inferenceStatus; }
    public AnnotationSampleStatusEnum getAnnotationStatus() { return annotationStatus; }
    public void setAnnotationStatus(AnnotationSampleStatusEnum annotationStatus) { this.annotationStatus = annotationStatus; }
    public Boolean getHasModelDiff() { return hasModelDiff; }
    public void setHasModelDiff(Boolean hasModelDiff) { this.hasModelDiff = hasModelDiff; }
    public Integer getCandidateBadcaseFieldCode() { return candidateBadcaseFieldCode; }
    public void setCandidateBadcaseFieldCode(Integer candidateBadcaseFieldCode) { this.candidateBadcaseFieldCode = candidateBadcaseFieldCode; }
}
