package com.jd.mallcoo.pojo.mongo.eval;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/** 每任务每样本唯一一篇的运行态文档。 */
@Document(collection = "model_eval_task_sample")
public class EvaluationTaskSample extends BaseEntity {
    /** 评估任务 ID。 */
    @Field("task_id")
    private Long taskId;
    /** 不可变评测集样本 ID。 */
    @Field("set_item_id")
    private Long setItemId;
    /** 推理必需的图片地址副本。 */
    @Field("image_url")
    private String imageUrl;
    /** 推理状态编码。 */
    @Field("inference_status")
    private Integer inferenceStatus;
    /** 已失败尝试次数。 */
    @Field("inference_retry_count")
    private Integer inferenceRetryCount;
    /** 本次领取时间。 */
    @Field("inference_started_at")
    private LocalDateTime inferenceStartedAt;
    /** 推理终结时间。 */
    @Field("inference_finished_at")
    private LocalDateTime inferenceFinishedAt;
    /** 当前推理请求 ID。 */
    @Field("inference_request_id")
    private String inferenceRequestId;
    /** 最后错误摘要。 */
    @Field("inference_last_error")
    private String inferenceLastError;
    /** 候选字段值；连续失败三次时明确为 null。 */
    @Field("candidate_values")
    private List<FieldValue> candidateValues;
    /** 候选推理元数据。 */
    @Field("candidate_meta")
    private CandidateMeta candidateMeta;
    /** 模型差异摘要。 */
    @Field("model_diff")
    private ModelDiff modelDiff;
    /** 样本标注状态编码。 */
    @Field("annotation_status")
    private Integer annotationStatus;
    /** 首次有效回调幂等键。 */
    @Field("annotation_callback_id")
    private String annotationCallbackId;
    /** 首次有效人工真值，写入后冻结。 */
    @Field("ground_truth_values")
    private List<FieldValue> groundTruthValues;
    /** 标签样本的排除标记；存在时人工真值固定为 null。 */
    @Field("annotation_label")
    private AnnotationLabel annotationLabel;
    /** 标注差异摘要。 */
    @Field("label_diff")
    private LabelDiff labelDiff;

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
    public List<FieldValue> getCandidateValues() { return candidateValues; }
    public void setCandidateValues(List<FieldValue> candidateValues) { this.candidateValues = candidateValues; }
    public CandidateMeta getCandidateMeta() { return candidateMeta; }
    public void setCandidateMeta(CandidateMeta candidateMeta) { this.candidateMeta = candidateMeta; }
    public ModelDiff getModelDiff() { return modelDiff; }
    public void setModelDiff(ModelDiff modelDiff) { this.modelDiff = modelDiff; }
    public Integer getAnnotationStatus() { return annotationStatus; }
    public void setAnnotationStatus(Integer annotationStatus) { this.annotationStatus = annotationStatus; }
    public String getAnnotationCallbackId() { return annotationCallbackId; }
    public void setAnnotationCallbackId(String annotationCallbackId) { this.annotationCallbackId = annotationCallbackId; }
    public List<FieldValue> getGroundTruthValues() { return groundTruthValues; }
    public void setGroundTruthValues(List<FieldValue> groundTruthValues) { this.groundTruthValues = groundTruthValues; }
    public AnnotationLabel getAnnotationLabel() { return annotationLabel; }
    public void setAnnotationLabel(AnnotationLabel annotationLabel) { this.annotationLabel = annotationLabel; }
    public LabelDiff getLabelDiff() { return labelDiff; }
    public void setLabelDiff(LabelDiff labelDiff) { this.labelDiff = labelDiff; }
}
