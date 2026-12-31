package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;


/**
 * 回调/通知记录
 *
 * @author zhangzhiheng19
 */
@Document(collection = "ApiReaction")
public class ApiReaction {

    /**
     * 主键
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 唯一id
     */
    @Field("UniqueId")
    private String uniqueId;

    /**
     * TraceId
     */
    @Field("TraceId")
    private String traceId;

    /**
     * 应用id
     */
    @Field("AppId")
    private String appId;

    /**
     * 项目id
     */
    @Field("MallId")
    private long mallId;

    /**
     * 集团id
     */
    @Field("GroupId")
    private long groupId;

    /**
     * 请求类型 0-回调 1-通知
     */
    @Field("Type")
    private int type;

    @Field("Source")
    private int source;

    /**
     * 源系统身份标识
     */
    @Field("SourceSystem")
    private String sourceSystem;

    /**
     * 优先级，0-低 1-高。此字段标志着该笔通知是否走快速通道
     */
    @Field("Priority")
    private Integer priority;

    /**
     * 开放平台接口地址
     */
    @Field("OpenApiUrl")
    private String openApiUrl;

    /**
     * 通知Code
     */
    @Field("NotifyCode")
    private String notifyCode;

    /**
     * 调用第三方的地址
     */
    @Field("CallbackUrl")
    private String callbackUrl;

    /**
     * 业务系统配置的回调/通知接口地址
     */
    @Field("BizCallbackUrl")
    private String bizCallbackUrl;

    /**
     * 业务系统发给第三方的json请求数据(未加密)
     */
    @Field("RequestJson")
    private String requestJson;

    /**
     * 状态 0-等待中 1-成功 2-遗留失败状态 3-调用第三方失败 4-加密/签名失败 5-处理中
     */
    @Field("Status")
    private int status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 下次可处理时间，Mongo队列调度字段
     */
    @Field("NextRunTime")
    private LocalDateTime nextRunTime;

    /**
     * 失败重试次数
     */
    @Field("RetryCount")
    private int retryCount;

    /**
     * 最近一次被Worker领取/处理完成时间
     */
    @Field("LastProcessTime")
    private LocalDateTime lastProcessTime;

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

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

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getOpenApiUrl() {
        return this.openApiUrl;
    }

    public void setOpenApiUrl(String openApiUrl) {
        this.openApiUrl = openApiUrl;
    }

    public String getCallbackUrl() {
        return this.callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }

    public String getBizCallbackUrl() {
        return this.bizCallbackUrl;
    }

    public void setBizCallbackUrl(String bizCallbackUrl) {
        this.bizCallbackUrl = bizCallbackUrl;
    }

    public String getRequestJson() {
        return this.requestJson;
    }

    public void setRequestJson(String requestJson) {
        this.requestJson = requestJson;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return this.createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return this.updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getNextRunTime() {
        return nextRunTime;
    }

    public void setNextRunTime(LocalDateTime nextRunTime) {
        this.nextRunTime = nextRunTime;
    }

    public int getRetryCount() {
        return retryCount;
    }

    public void setRetryCount(int retryCount) {
        this.retryCount = retryCount;
    }

    public LocalDateTime getLastProcessTime() {
        return lastProcessTime;
    }

    public void setLastProcessTime(LocalDateTime lastProcessTime) {
        this.lastProcessTime = lastProcessTime;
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

    public String getSourceSystem() {
        return this.sourceSystem;
    }

    public void setSourceSystem(String sourceSystem) {
        this.sourceSystem = sourceSystem;
    }

    public Integer getPriority() {
        return this.priority;
    }

    public void setPriority(Integer priority) {
        this.priority = priority;
    }

    public String getNotifyCode() {
        return this.notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }

    @Override
    public String toString() {
        return "ApiReaction{" +
                "id=" + id +
                ", uniqueId='" + uniqueId + '\'' +
                ", traceId='" + traceId + '\'' +
                ", appId='" + appId + '\'' +
                ", type=" + type +
                '}';
    }
}
