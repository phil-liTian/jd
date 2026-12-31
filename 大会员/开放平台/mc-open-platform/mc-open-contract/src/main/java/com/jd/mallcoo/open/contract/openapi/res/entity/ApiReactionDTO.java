package com.jd.mallcoo.open.contract.openapi.res.entity;

/**
 * @author zhangzhiheng19
 */
public class ApiReactionDTO {

    /**
     * 主键
     */
    private long id;

    /**
     * 唯一id
     */
    private String uniqueId;

    /**
     * TraceId
     */
    private String traceId;

    /**
     * 应用id
     */
    private String appId;

    /**
     * 项目id
     */
    private long mallId;

    /**
     * 集团id
     */
    private long groupId;

    /**
     * 请求类型 0-回调 1-通知
     */
    private int type;

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getUniqueId() {
        return this.uniqueId;
    }

    public void setUniqueId(String uniqueId) {
        this.uniqueId = uniqueId;
    }

    public String getTraceId() {
        return this.traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }

    public String getAppId() {
        return this.appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public long getMallId() {
        return this.mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getGroupId() {
        return this.groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
