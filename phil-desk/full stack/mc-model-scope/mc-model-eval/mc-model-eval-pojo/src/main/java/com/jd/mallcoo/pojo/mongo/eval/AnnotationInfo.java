package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/** 任务唯一一次标注的有界元数据。 */
public class AnnotationInfo {
    /** 标注状态编码。 */
    @Field("status")
    private Integer status;
    /** 外部标注工单 ID。 */
    @Field("external_task_id")
    private Long externalTaskId;
    /** 本次派发的样本数。 */
    @Field("sample_count")
    private Long sampleCount;
    /** 当前标注结果回流的稳定幂等标识。 */
    @Field("callback_request_id")
    private String callbackRequestId;
    /** 最近一次创建外部工单失败原因。 */
    @Field("last_error")
    private String lastError;
    /** 有效回流数。 */
    @Field("valid_count")
    private Long validCount;
    /** 无效回流数。 */
    @Field("invalid_count")
    private Long invalidCount;
    /** 创建时间。 */
    @Field("created_at")
    private LocalDateTime createdAt;
    /** 完成时间。 */
    @Field("finished_at")
    private LocalDateTime finishedAt;

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Long getExternalTaskId() { return externalTaskId; }
    public void setExternalTaskId(Long externalTaskId) { this.externalTaskId = externalTaskId; }
    public Long getSampleCount() { return sampleCount; }
    public void setSampleCount(Long sampleCount) { this.sampleCount = sampleCount; }
    public String getCallbackRequestId() { return callbackRequestId; }
    public void setCallbackRequestId(String callbackRequestId) { this.callbackRequestId = callbackRequestId; }
    public String getLastError() { return lastError; }
    public void setLastError(String lastError) { this.lastError = lastError; }
    public Long getValidCount() { return validCount; }
    public void setValidCount(Long validCount) { this.validCount = validCount; }
    public Long getInvalidCount() { return invalidCount; }
    public void setInvalidCount(Long invalidCount) { this.invalidCount = invalidCount; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
    public LocalDateTime getFinishedAt() { return finishedAt; }
    public void setFinishedAt(LocalDateTime finishedAt) { this.finishedAt = finishedAt; }
}
