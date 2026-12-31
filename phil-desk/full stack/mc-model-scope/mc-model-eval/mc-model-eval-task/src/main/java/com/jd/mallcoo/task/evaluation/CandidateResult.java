package com.jd.mallcoo.task.evaluation;

import com.jd.mallcoo.pojo.mongo.eval.CandidateMeta;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;

import java.util.List;

/** 由策略标准化后的候选结果。 */
public class CandidateResult {
    private boolean degraded;
    private List<FieldValue> values;
    private CandidateMeta meta;

    public static CandidateResult degraded() {
        var result = new CandidateResult();
        result.setDegraded(true);
        return result;
    }

    public boolean isDegraded() { return degraded; }
    public void setDegraded(boolean degraded) { this.degraded = degraded; }
    public List<FieldValue> getValues() { return values; }
    public void setValues(List<FieldValue> values) { this.values = values; }
    public CandidateMeta getMeta() { return meta; }
    public void setMeta(CandidateMeta meta) { this.meta = meta; }
}
