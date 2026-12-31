package com.jd.mallcoo.open.contract.proxy.request;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class EnqueueRequest {

    /**
     * 日志TraceID（可选）
     */
    private String traceID;

    /**
     * 分配给应用的唯一标识（必填）
     */
    private String appID;

    /**
     * 相对路径（如：/api/values）（必填）
     */
    private String routeUrl;

    /**
     * 项目ID（可选）
     */
    private Long mallID;

    /**
     * 暂存区独立限流的业务标识（可选）
     */
    private String suffix;

    /**
     * 回调Api的参数（必填）
     */
    private String data;

    /**
     * 是否延迟执行
     */
    private boolean isDelay;

    /**
     * 延迟执行时间
     */
    private LocalDateTime delayTime;

    /**
     * 是否顺序执行
     */
    private boolean isSeqMsg;

    /**
     * 顺序执行标识1
     */
    private String uniqueID;

    /**
     * 顺序执行标识2
     */
    private long sequenceID;

    public String getTraceID() {
        return this.traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getAppID() {
        return this.appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getRouteUrl() {
        return this.routeUrl;
    }

    public void setRouteUrl(String routeUrl) {
        this.routeUrl = routeUrl;
    }

    public Long getMallID() {
        return this.mallID;
    }

    public void setMallID(Long mallID) {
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

    public LocalDateTime getDelayTime() {
        return this.delayTime;
    }

    public void setDelayTime(LocalDateTime delayTime) {
        this.delayTime = delayTime;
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
