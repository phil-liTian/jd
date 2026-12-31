package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

public class MemberRetainApiEvent extends BaseApiMsg {
    /**
     * crmUserID必填
     */
    @JsonProperty("RefID")
    private Long userId;
    /**
     * 当前卡等级ID
     */
    @JsonProperty("CurCardCode")
    private Long curCardID;

    /**
     * 当前卡等级名称
     */
    @UrlEncode
    private String curCardTitle;

    /**
     * 目标卡等级ID
     */
    @JsonProperty("TargetCardCode")
    private Long targetCardID;

    /**
     * 目标卡等级名称
     */
    @UrlEncode
    private String targetCardTitle;

    /**
     * 保级时间
     */
    public LocalDateTime executionTime;

    /**
     * 备注
     */
    @UrlEncode
    private String remark;

    /**
     * 是否发送消息
     */
    @JsonProperty("IsMessageSwitch")
    private Boolean isMessageSwitch;

    /**
     * 发送时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    public Boolean getMessageSwitch() {
        return isMessageSwitch;
    }

    public void setMessageSwitch(Boolean messageSwitch) {
        isMessageSwitch = messageSwitch;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getCurCardID() {
        return curCardID;
    }

    public void setCurCardID(Long curCardID) {
        this.curCardID = curCardID;
    }

    public String getCurCardTitle() {
        return curCardTitle;
    }

    public void setCurCardTitle(String curCardTitle) {
        this.curCardTitle = curCardTitle;
    }

    public Long getTargetCardID() {
        return targetCardID;
    }

    public void setTargetCardID(Long targetCardID) {
        this.targetCardID = targetCardID;
    }

    public String getTargetCardTitle() {
        return targetCardTitle;
    }

    public void setTargetCardTitle(String targetCardTitle) {
        this.targetCardTitle = targetCardTitle;
    }

    public LocalDateTime getExecutionTime() {
        return executionTime;
    }

    public void setExecutionTime(LocalDateTime executionTime) {
        this.executionTime = executionTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
