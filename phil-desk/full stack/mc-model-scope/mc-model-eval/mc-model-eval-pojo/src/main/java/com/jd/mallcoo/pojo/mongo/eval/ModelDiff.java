package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/** 基线与候选的差异摘要。 */
public class ModelDiff {
    /** 候选结果是否可比较。 */
    @Field("comparable")
    private Boolean comparable;
    /** 是否存在字段差异；不可比较时为 null。 */
    @Field("has_diff")
    private Boolean hasDiff;
    /** 变化字段数量。 */
    @Field("changed_count")
    private Integer changedCount;
    /** 变化字段 code。 */
    @Field("changed_codes")
    private List<Integer> changedCodes;

    public Boolean getComparable() { return comparable; }
    public void setComparable(Boolean comparable) { this.comparable = comparable; }
    public Boolean getHasDiff() { return hasDiff; }
    public void setHasDiff(Boolean hasDiff) { this.hasDiff = hasDiff; }
    public Integer getChangedCount() { return changedCount; }
    public void setChangedCount(Integer changedCount) { this.changedCount = changedCount; }
    public List<Integer> getChangedCodes() { return changedCodes; }
    public void setChangedCodes(List<Integer> changedCodes) { this.changedCodes = changedCodes; }
}
