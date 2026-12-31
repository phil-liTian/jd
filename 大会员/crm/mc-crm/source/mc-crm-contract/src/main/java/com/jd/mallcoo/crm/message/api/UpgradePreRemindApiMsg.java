package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 升级预提醒 API 消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UpgradePreRemindApiMsg extends BaseApiMsg {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 当前等级名称
     */
    @JsonProperty("CurrentGrade")
    @UrlEncode
    private String currentCardTitle;

    /**
     * 目标等级名称
     */
    @JsonProperty("TargetGrade")
    @UrlEncode
    private String targetCardTitle;

    /**
     * 升级时间
     */
    @JsonProperty("GradeUpTime")
    private LocalDateTime gradeUpTime;

    /**
     * 升级备注
     */
    @JsonProperty("Desc")
    @UrlEncode
    private String remark;

    /**
     * 升级条件值
     */
    @JsonProperty("ConditionValue")
    private String conditionValue;

    /**
     * 当前进度值
     */
    @JsonProperty("CurrentValue")
    private String currentValue;

    /**
     * 消息发送时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    /**
     * 当前进度描述
     */
    @JsonProperty("CurvalueDesc")
    @UrlEncode
    private String curvalueDesc;

    public String getCurvalueDesc() {
        return curvalueDesc;
    }

    public void setCurvalueDesc(String curvalueDesc) {
        this.curvalueDesc = curvalueDesc;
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
