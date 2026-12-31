package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/** 基线、候选相对人工真值的差异摘要。 */
public class LabelDiff {
    /** 基线与真值不一致的字段 code。 */
    @Field("baseline_changed_codes")
    private List<Integer> baselineChangedCodes;
    /** 候选与真值不一致的字段 code；降级样本为 null。 */
    @Field("candidate_changed_codes")
    private List<Integer> candidateChangedCodes;

    public List<Integer> getBaselineChangedCodes() { return baselineChangedCodes; }
    public void setBaselineChangedCodes(List<Integer> baselineChangedCodes) { this.baselineChangedCodes = baselineChangedCodes; }
    public List<Integer> getCandidateChangedCodes() { return candidateChangedCodes; }
    public void setCandidateChangedCodes(List<Integer> candidateChangedCodes) { this.candidateChangedCodes = candidateChangedCodes; }
}
