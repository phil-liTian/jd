package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 券即将过期消息通知任务表
 */
@Document(collection = "CouponBeToExpireMsgTask")
public class CouponBeToExpireMsgTask {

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
     * 用户ID
     */
    @Field("UserID")
    private long userID;

    /**
     * 时间天标识，例：20220314
     */
    @Field("Day")
    private int day;

    /**
     * 关联ID，用于查数据用
     */
    @Field("RefID")
    private String refID;

    /**
     * 是否处理成功
     */
    @Field("IsSuccess")
    private boolean isSuccess;

    /**
     * 发送时间
     */
    @Field("SendTime")
    private LocalDateTime sendTime;

    /**
     * 请求入参（Json字符串）
     */
    @Field("Params")
    private Map<String, String> params;

    /**
     * 执行描述
     */
    @Field("Desc")
    private String desc;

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

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public int getDay() {
        return day;
    }

    public void setDay(int day) {
        this.day = day;
    }

    public String getRefID() {
        return this.refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public boolean getIsSuccess() {
        return isSuccess;
    }

    public void setIsSuccess(boolean isSuccess) {
        this.isSuccess = isSuccess;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public Map<String, String> getParams() {
        return params;
    }

    public void setParams(Map<String, String> params) {
        this.params = params;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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
