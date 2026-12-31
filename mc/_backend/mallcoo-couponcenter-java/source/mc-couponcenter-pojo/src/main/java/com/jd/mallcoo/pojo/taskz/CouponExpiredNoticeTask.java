package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 券过期后通知相关业务系统 任务
 */
@Document(collection = "CouponExpiredNoticeTask")
public class CouponExpiredNoticeTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券ID
     */
    @Field("CVIID")
    private long cviid;

    /**
     * 渠道分类ID
     */
    @Field("PutInChannelID")
    private long putInChannelID;

    /**
     * 事务ID【三级渠道ID】
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @Field("TraceID")
    private String traceID;

    /**
     * 过期时间
     */
    @Field("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 执行次数
     */
    @Field("ExecuteCount")
    private int executeCount;

    /**
     * 是否已处理（true：已处理）
     */
    @Field("IsProcess")
    private boolean isProcess;

    /**
     * 请求结果
     * Key：请求的业务系统标识（团购、……）
     * Value：请求的业务系统是否成功（True：成功）
     * 注：做简单的任务分发，如果有部分业务系统调用失败，则下次只调用失败的部分业务系统
     */
    @Field("RequestResult")
    private Map<String, Boolean> requestResult;

    /**
     * 请求描述
     * 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_请求参数}
     */
    @Field("Request")
    private String request;

    /**
     * 响应描述
     * 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_响应参数}
     */
    @Field("Response")
    private String response;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 构造函数初始化基础参数值
     */
    public CouponExpiredNoticeTask() {
        LocalDateTime nowTime = LocalDateTime.now();
        this.createTime = nowTime;
        this.updateTime = nowTime;
        this.isProcess = false;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getCVIID() {
        return cviid;
    }

    public void setCVIID(long cviid) {
        this.cviid = cviid;
    }

    public long getPutInChannelID() {
        return this.putInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public String getBussinessID() {
        return this.bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

    public String getTraceID() {
        return this.traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public int getExecuteCount() {
        return executeCount;
    }

    public void setExecuteCount(int executeCount) {
        this.executeCount = executeCount;
    }

    public boolean getIsProcess() {
        return isProcess;
    }

    public void setIsProcess(boolean isProcess) {
        this.isProcess = isProcess;
    }

    public Map<String, Boolean> getRequestResult() {
        return requestResult;
    }

    public void setRequestResult(Map<String, Boolean> requestResult) {
        this.requestResult = requestResult;
    }

    public String getRequest() {
        return request;
    }

    public void setRequest(String request) {
        this.request = request;
    }

    public String getResponse() {
        return response;
    }

    public void setResponse(String response) {
        this.response = response;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
