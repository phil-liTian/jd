package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/** 任务唯一且不可覆盖的报告。 */
public class EvaluationReport {
    /** 报告 ID，BSON Long。 */
    @Field("report_id")
    private Long reportId;
    /** 报告类型编码。 */
    @Field("report_type")
    private Integer reportType;
    /** 评估类型编码，前端据此选择独立报告组件。 */
    @Field("evaluation_type")
    private Integer evaluationType;
    /** 报告数据结构版本，便于后续分类评估独立演进。 */
    @Field("schema_version")
    private String schemaVersion;
    /** 评测集 ID。 */
    @Field("set_id")
    private Long setId;
    /** 候选模型 ID。 */
    @Field("candidate_model_id")
    private Long candidateModelId;
    /** 指标快照。 */
    @Field("metrics")
    private EvaluationMetrics metrics;
    /** 生成时间。 */
    @Field("generated_at")
    private LocalDateTime generatedAt;

    public Long getReportId() { return reportId; }
    public void setReportId(Long reportId) { this.reportId = reportId; }
    public Integer getReportType() { return reportType; }
    public void setReportType(Integer reportType) { this.reportType = reportType; }
    public Integer getEvaluationType() { return evaluationType; }
    public void setEvaluationType(Integer evaluationType) { this.evaluationType = evaluationType; }
    public String getSchemaVersion() { return schemaVersion; }
    public void setSchemaVersion(String schemaVersion) { this.schemaVersion = schemaVersion; }
    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
    public Long getCandidateModelId() { return candidateModelId; }
    public void setCandidateModelId(Long candidateModelId) { this.candidateModelId = candidateModelId; }
    public EvaluationMetrics getMetrics() { return metrics; }
    public void setMetrics(EvaluationMetrics metrics) { this.metrics = metrics; }
    public LocalDateTime getGeneratedAt() { return generatedAt; }
    public void setGeneratedAt(LocalDateTime generatedAt) { this.generatedAt = generatedAt; }
}
