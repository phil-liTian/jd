package com.jd.mallcoo.crm.message.model;

import java.time.LocalDateTime;

/**
 * 升级预提醒消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UpgradePreRemindMsg extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 当前等级名称
     */
    private String currentCardTitle;

    /**
     * 目标等级名称
     */
    private String targetCardTitle;

    /**
     * 升级时间
     */
    private LocalDateTime gradeUpTime;

    /**
     * 升级备注
     */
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

    public String getCurvalueDesc() {
        return curvalueDesc;
    }

    public void setCurvalueDesc(String curvalueDesc) {
        this.curvalueDesc = curvalueDesc;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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
}
