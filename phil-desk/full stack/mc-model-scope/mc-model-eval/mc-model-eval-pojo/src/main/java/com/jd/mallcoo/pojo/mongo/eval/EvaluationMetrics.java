package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Map;

/** EXTRACTION 报告指标快照。 */
public class EvaluationMetrics {
    /** 任务总样本数。 */
    @Field("total_count")
    private Long totalCount;
    /** 可比较样本数。 */
    @Field("comparable_count")
    private Long comparableCount;
    /** 降级样本数。 */
    @Field("degraded_count")
    private Long degradedCount;
    /** 模型差异样本数。 */
    @Field("model_diff_count")
    private Long modelDiffCount;
    /** 有效标注样本数。 */
    @Field("labeled_count")
    private Long labeledCount;
    /** 基线完全命中样本数。 */
    @Field("baseline_exact_match_count")
    private Long baselineExactMatchCount;
    /** 候选完全命中样本数。 */
    @Field("candidate_exact_match_count")
    private Long candidateExactMatchCount;
    /** 按字段 code 统计的变化次数。 */
    @Field("changed_code_counts")
    private Map<Integer, Long> changedCodeCounts;
    /** 基线模型相对人工真值的字段错误次数，用于生成准确率快照。 */
    @Field("baseline_field_error_counts")
    private Map<Integer, Long> baselineFieldErrorCounts;
    /** 候选模型相对人工真值的字段错误次数，同时也是字段 badcase 数量。 */
    @Field("candidate_field_error_counts")
    private Map<Integer, Long> candidateFieldErrorCounts;
    /** 分母为任务总样本数的全量指标。 */
    @Field("global_accuracy")
    private AccuracyScopeMetrics globalAccuracy;
    /** 只统计有效人工标注样本的局部指标。 */
    @Field("local_accuracy")
    private AccuracyScopeMetrics localAccuracy;

    public Long getTotalCount() { return totalCount; }
    public void setTotalCount(Long totalCount) { this.totalCount = totalCount; }
    public Long getComparableCount() { return comparableCount; }
    public void setComparableCount(Long comparableCount) { this.comparableCount = comparableCount; }
    public Long getDegradedCount() { return degradedCount; }
    public void setDegradedCount(Long degradedCount) { this.degradedCount = degradedCount; }
    public Long getModelDiffCount() { return modelDiffCount; }
    public void setModelDiffCount(Long modelDiffCount) { this.modelDiffCount = modelDiffCount; }
    public Long getLabeledCount() { return labeledCount; }
    public void setLabeledCount(Long labeledCount) { this.labeledCount = labeledCount; }
    public Long getBaselineExactMatchCount() { return baselineExactMatchCount; }
    public void setBaselineExactMatchCount(Long baselineExactMatchCount) { this.baselineExactMatchCount = baselineExactMatchCount; }
    public Long getCandidateExactMatchCount() { return candidateExactMatchCount; }
    public void setCandidateExactMatchCount(Long candidateExactMatchCount) { this.candidateExactMatchCount = candidateExactMatchCount; }
    public Map<Integer, Long> getChangedCodeCounts() { return changedCodeCounts; }
    public void setChangedCodeCounts(Map<Integer, Long> changedCodeCounts) { this.changedCodeCounts = changedCodeCounts; }
    public Map<Integer, Long> getBaselineFieldErrorCounts() { return baselineFieldErrorCounts; }
    public void setBaselineFieldErrorCounts(Map<Integer, Long> baselineFieldErrorCounts) { this.baselineFieldErrorCounts = baselineFieldErrorCounts; }
    public Map<Integer, Long> getCandidateFieldErrorCounts() { return candidateFieldErrorCounts; }
    public void setCandidateFieldErrorCounts(Map<Integer, Long> candidateFieldErrorCounts) { this.candidateFieldErrorCounts = candidateFieldErrorCounts; }
    public AccuracyScopeMetrics getGlobalAccuracy() { return globalAccuracy; }
    public void setGlobalAccuracy(AccuracyScopeMetrics globalAccuracy) { this.globalAccuracy = globalAccuracy; }
    public AccuracyScopeMetrics getLocalAccuracy() { return localAccuracy; }
    public void setLocalAccuracy(AccuracyScopeMetrics localAccuracy) { this.localAccuracy = localAccuracy; }
}
