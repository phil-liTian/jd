package com.jd.mallcoo.task.evaluation;

import com.jd.mallcoo.pojo.mongo.eval.FieldValue;

import java.util.List;

/** 指标计算使用的单样本领域输入。 */
public class MetricSample {
    private List<FieldValue> baseline;
    private CandidateResult candidate;
    private List<FieldValue> groundTruth;

    public List<FieldValue> getBaseline() { return baseline; }
    public void setBaseline(List<FieldValue> baseline) { this.baseline = baseline; }
    public CandidateResult getCandidate() { return candidate; }
    public void setCandidate(CandidateResult candidate) { this.candidate = candidate; }
    public List<FieldValue> getGroundTruth() { return groundTruth; }
    public void setGroundTruth(List<FieldValue> groundTruth) { this.groundTruth = groundTruth; }
}
