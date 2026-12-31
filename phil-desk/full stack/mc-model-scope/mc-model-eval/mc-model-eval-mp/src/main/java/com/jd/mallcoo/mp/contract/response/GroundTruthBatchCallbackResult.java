package com.jd.mallcoo.mp.contract.response;

/** 一次性批量回流处理结果。 */
public class GroundTruthBatchCallbackResult {
    private long validCount;
    private long invalidCount;

    public long getValidCount() { return validCount; }
    public void setValidCount(long validCount) { this.validCount = validCount; }
    public long getInvalidCount() { return invalidCount; }
    public void setInvalidCount(long invalidCount) { this.invalidCount = invalidCount; }
}
