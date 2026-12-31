package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;


/**
 * 领券成功后的通知任务
 */
@Document(collection = "SendCouponNoticeTask")
public class SendCouponNoticeTask {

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
     * 操作渠道（CouponChangeChannelV2枚举）
     */
    @Field("ChangeChannel")
    private int changeChannel;

    /**
     * 卡券ID集合
     * 一条用单券发放配置，多条用多券发放配置
     */
    @Field("CVIList")
    private List<Long> cviList;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userID;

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
     * 请求描述
     */
    @Field("Request")
    private String request;

    /**
     * 响应描述
     */
    @Field("Response")
    private String response;

    /**
     * 是否已被锁住
     */
    @Field("IsLock")
    private boolean isLock;

    /**
     * 被锁住的时间
     */
    @Field("LockTime")
    private LocalDateTime lockTime;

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
     * 构造函数
     */
    public SendCouponNoticeTask() {
        this.executeCount = 0;
        this.isProcess = false;
        this.isLock = false;
        this.createTime = LocalDateTime.now();
        this.updateTime = this.createTime;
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

    public int getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        this.changeChannel = changeChannel;
    }

    public List<Long> getCVIList() {
        return cviList;
    }

    public void setCVIList(List<Long> cviList) {
        this.cviList = cviList;
    }

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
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

    public boolean getIsLock() {
        return isLock;
    }

    public void setIsLock(boolean isLock) {
        this.isLock = isLock;
    }

    public LocalDateTime getLockTime() {
        return lockTime;
    }

    public void setLockTime(LocalDateTime lockTime) {
        this.lockTime = lockTime;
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
