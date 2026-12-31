package com.jd.mallcoo.crm.message.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 升级预提醒 MQ 消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UpgradePreRemindMqMsg extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 当前等级名称
     */
    @JsonProperty("currentGrade")
    private String currentCardTitle;

    /**
     * 目标等级名称
     */
    @JsonProperty("targetGrade")
    private String targetCardTitle;

    /**
     * 升级时间
     */
    private LocalDateTime gradeUpTime;

    /**
     * 升级备注
     */
    @JsonProperty("desc")
    private String remark;

    /**
     * 升级条件值
     */
    private String conditionValue;

    /**
     * 当前进度值
     */
    private String currentValue;

    /**
     * 消息发送时间
     */
    private LocalDateTime sendTime;

    /**
     * 当前进度描述
     */
    private String curvalueDesc;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCurrentCardTitle() {
        return currentCardTitle;
    }

    public void setCurrentCardTitle(String currentCardTitle) {
        this.currentCardTitle = currentCardTitle;
    }

    public String getTargetCardTitle() {
        return targetCardTitle;
    }

    public void setTargetCardTitle(String targetCardTitle) {
        this.targetCardTitle = targetCardTitle;
    }

    public LocalDateTime getGradeUpTime() {
        return gradeUpTime;
    }

    public void setGradeUpTime(LocalDateTime gradeUpTime) {
        this.gradeUpTime = gradeUpTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(String conditionValue) {
        this.conditionValue = conditionValue;
    }

    public String getCurrentValue() {
        return currentValue;
    }

    public void setCurrentValue(String currentValue) {
        this.currentValue = currentValue;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public String getCurvalueDesc() {
        return curvalueDesc;
    }

    public void setCurvalueDesc(String curvalueDesc) {
        this.curvalueDesc = curvalueDesc;
    }
}
