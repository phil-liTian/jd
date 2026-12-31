package com.jd.mallcoo.mp.contract.response;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.eval.CandidateMeta;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationLabel;
import com.jd.mallcoo.pojo.mongo.eval.LabelDiff;
import com.jd.mallcoo.pojo.mongo.eval.ModelDiff;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.util.List;

/** 任务样本运行态资源。 */
@Schema(description = "任务样本运行态资源")
public class EvaluationTaskSampleDto extends BaseDTO {
    private Long id;
    private Long taskId;
    private Long setItemId;
    private String imageUrl;
    private Integer inferenceStatus;
    private Integer inferenceRetryCount;
    private LocalDateTime inferenceStartedAt;
    private LocalDateTime inferenceFinishedAt;
    private String inferenceRequestId;
    private String inferenceLastError;
    /** 不可变评测集中的 Baseline 结果，供任务样本详情横向比较。 */
    private List<FieldValueDto> baselineValues;
    private List<FieldValueDto> candidateValues;
    private CandidateMeta candidateMeta;
    private ModelDiff modelDiff;
    private Integer annotationStatus;
    private String annotationCallbackId;
    private List<FieldValueDto> groundTruthValues;
    private AnnotationLabel annotationLabel;
    private LabelDiff labelDiff;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public Long getSetItemId() { return setItemId; }
    public void setSetItemId(Long setItemId) { this.setItemId = setItemId; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public Integer getInferenceStatus() { return inferenceStatus; }
    public void setInferenceStatus(Integer inferenceStatus) { this.inferenceStatus = inferenceStatus; }
    public Integer getInferenceRetryCount() { return inferenceRetryCount; }
    public void setInferenceRetryCount(Integer inferenceRetryCount) { this.inferenceRetryCount = inferenceRetryCount; }
    public LocalDateTime getInferenceStartedAt() { return inferenceStartedAt; }
    public void setInferenceStartedAt(LocalDateTime inferenceStartedAt) { this.inferenceStartedAt = inferenceStartedAt; }
    public LocalDateTime getInferenceFinishedAt() { return inferenceFinishedAt; }
    public void setInferenceFinishedAt(LocalDateTime inferenceFinishedAt) { this.inferenceFinishedAt = inferenceFinishedAt; }
    public String getInferenceRequestId() { return inferenceRequestId; }
    public void setInferenceRequestId(String inferenceRequestId) { this.inferenceRequestId = inferenceRequestId; }
    public String getInferenceLastError() { return inferenceLastError; }
    public void setInferenceLastError(String inferenceLastError) { this.inferenceLastError = inferenceLastError; }
    public List<FieldValueDto> getBaselineValues() { return baselineValues; }
    public void setBaselineValues(List<FieldValueDto> baselineValues) { this.baselineValues = baselineValues; }
    public List<FieldValueDto> getCandidateValues() { return candidateValues; }
    public void setCandidateValues(List<FieldValueDto> candidateValues) { this.candidateValues = candidateValues; }
    public CandidateMeta getCandidateMeta() { return candidateMeta; }
    public void setCandidateMeta(CandidateMeta candidateMeta) { this.candidateMeta = candidateMeta; }
    public ModelDiff getModelDiff() { return modelDiff; }
    public void setModelDiff(ModelDiff modelDiff) { this.modelDiff = modelDiff; }
    public Integer getAnnotationStatus() { return annotationStatus; }
    public void setAnnotationStatus(Integer annotationStatus) { this.annotationStatus = annotationStatus; }
    public String getAnnotationCallbackId() { return annotationCallbackId; }
    public void setAnnotationCallbackId(String annotationCallbackId) { this.annotationCallbackId = annotationCallbackId; }
    public List<FieldValueDto> getGroundTruthValues() { return groundTruthValues; }
    public void setGroundTruthValues(List<FieldValueDto> groundTruthValues) { this.groundTruthValues = groundTruthValues; }
    public AnnotationLabel getAnnotationLabel() { return annotationLabel; }
    public void setAnnotationLabel(AnnotationLabel annotationLabel) { this.annotationLabel = annotationLabel; }
    public LabelDiff getLabelDiff() { return labelDiff; }
    public void setLabelDiff(LabelDiff labelDiff) { this.labelDiff = labelDiff; }
}
