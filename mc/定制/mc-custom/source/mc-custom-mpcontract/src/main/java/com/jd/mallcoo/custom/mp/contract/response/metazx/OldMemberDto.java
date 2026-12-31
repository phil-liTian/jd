package com.jd.mallcoo.custom.mp.contract.response.metazx;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.dto.OperateLog;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
public class OldMemberDto {
    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime updateTime;
    /**
     * 旧的userId
     */
    @JsonProperty("OldUserId")
    private String oldUserId;
    /**
     * 旧的用户创建时间
     */
    @JsonProperty("OldCreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime oldCreateTime;
    /**
     * 旧站点匹配我们mp站点的卡等级ID
     */
    @JsonProperty("OldCardTypeId")
    private long oldCardTypeID;

    /**
     * 旧站点匹配我们mp站点的卡等级名称
     */
    @JsonProperty("OldCardTitle")
    private String oldCardTitle;
    /**
     * 旧会员积分
     */
    @JsonProperty("Integral")
    private double integral;
    /**
     *    小程序openid
     */
    @JsonProperty("MiniOpenId")
    private String miniOpenId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private  String mobile;
    /**
     * 绑定时 的卡等级ID
     */
    @JsonProperty("CurrentCardTypeId")
    private long currentCardTypeID;
    /**
     * 绑定时的卡等级名称
     */
    @JsonProperty("CurrentCardTitle")
    private String currentCardTitle;
    /**
     * 是否绑定
     */
    @JsonProperty("IsBind")
    private boolean hasBind;

    /**
     * 日志
     */
    @JsonProperty(value = "Logs")
    private List<OperateLog> logs;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public String getOldUserId() {
        return oldUserId;
    }

    public void setOldUserId(String oldUserId) {
        this.oldUserId = oldUserId;
    }

    public LocalDateTime getOldCreateTime() {
        return oldCreateTime;
    }

    public void setOldCreateTime(LocalDateTime oldCreateTime) {
        this.oldCreateTime = oldCreateTime;
    }

    public long getOldCardTypeID() {
        return oldCardTypeID;
    }

    public void setOldCardTypeID(long oldCardTypeID) {
        this.oldCardTypeID = oldCardTypeID;
    }

    public String getOldCardTitle() {
        return oldCardTitle;
    }

    public void setOldCardTitle(String oldCardTitle) {
        this.oldCardTitle = oldCardTitle;
    }

    public double getIntegral() {
        return integral;
    }

    public void setIntegral(double integral) {
        this.integral = integral;
    }

    public String getMiniOpenId() {
        return miniOpenId;
    }

    public void setMiniOpenId(String miniOpenId) {
        this.miniOpenId = miniOpenId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getCurrentCardTypeID() {
        return currentCardTypeID;
    }

    public void setCurrentCardTypeID(long currentCardTypeID) {
        this.currentCardTypeID = currentCardTypeID;
    }

    public String getCurrentCardTitle() {
        return currentCardTitle;
    }

    public void setCurrentCardTitle(String currentCardTitle) {
        this.currentCardTitle = currentCardTitle;
    }

    public boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(boolean hasBind) {
        this.hasBind = hasBind;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
