package com.jd.mallcoo.cardvoucher.client.hangfire.entity;

/**
 * @author gelian
 * @date 2022/7/12
 */
public class BatchEnqueueInfoOut {
    private long mallID;

    private String suffix;

    private String data;

    private boolean isDelay;

    //注释是因为用不上此字段，又怕放着会因为时间格式导致报错
    //private LocalDateTime delayTime;

    private boolean isSeqMsg;

    private String uniqueID;

    private long sequenceID;

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getSuffix() {
        return this.suffix;
    }

    public void setSuffix(String suffix) {
        this.suffix = suffix;
    }

    public String getData() {
        return this.data;
    }

    public void setData(String data) {
        this.data = data;
    }

    public boolean getIsDelay() {
        return this.isDelay;
    }

    public void setIsDelay(boolean delay) {
        this.isDelay = delay;
    }

    public boolean getIsSeqMsg() {
        return this.isSeqMsg;
    }

    public void setIsSeqMsg(boolean seqMsg) {
        this.isSeqMsg = seqMsg;
    }

    public String getUniqueID() {
        return this.uniqueID;
    }

    public void setUniqueID(String uniqueID) {
        this.uniqueID = uniqueID;
    }

    public long getSequenceID() {
        return this.sequenceID;
    }

    public void setSequenceID(long sequenceID) {
        this.sequenceID = sequenceID;
    }
}
