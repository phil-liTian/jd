package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/** 全量或标注局部范围的准确率快照。 */
public class AccuracyScopeMetrics {
    /** 公式使用的分母。全量范围为任务总样本数，局部范围为有效标注样本数。 */
    @Field("sample_count")
    private Long sampleCount;
    /** 范围中实际拥有人工作为真值的样本数，便于解释全量指标覆盖率。 */
    @Field("ground_truth_count")
    private Long groundTruthCount;
    @Field("baseline")
    private ModelAccuracyMetrics baseline;
    @Field("candidate")
    private ModelAccuracyMetrics candidate;

    public Long getSampleCount() { return sampleCount; }
    public void setSampleCount(Long sampleCount) { this.sampleCount = sampleCount; }
    public Long getGroundTruthCount() { return groundTruthCount; }
    public void setGroundTruthCount(Long groundTruthCount) { this.groundTruthCount = groundTruthCount; }
    public ModelAccuracyMetrics getBaseline() { return baseline; }
    public void setBaseline(ModelAccuracyMetrics baseline) { this.baseline = baseline; }
    public ModelAccuracyMetrics getCandidate() { return candidate; }
    public void setCandidate(ModelAccuracyMetrics candidate) { this.candidate = candidate; }
}
