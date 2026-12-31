package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/** 任务级推理汇总。 */
public class InferenceSummary {
    /** 总样本数。 */
    @Field("total_count")
    private Long totalCount;
    /** 已完成样本数。 */
    @Field("terminal_count")
    private Long terminalCount;
    /** 正常成功样本数。 */
    @Field("normal_success_count")
    private Long normalSuccessCount;
    /** 连续失败后降级终结的样本数。 */
    @Field("degraded_count")
    private Long degradedCount;

    public Long getTotalCount() { return totalCount; }
    public void setTotalCount(Long totalCount) { this.totalCount = totalCount; }
    public Long getTerminalCount() { return terminalCount; }
    public void setTerminalCount(Long terminalCount) { this.terminalCount = terminalCount; }
    public Long getNormalSuccessCount() { return normalSuccessCount; }
    public void setNormalSuccessCount(Long normalSuccessCount) { this.normalSuccessCount = normalSuccessCount; }
    public Long getDegradedCount() { return degradedCount; }
    public void setDegradedCount(Long degradedCount) { this.degradedCount = degradedCount; }
}
