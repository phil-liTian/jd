package com.jd.mallcoo.sms.center.openapi20.contract.request.shangxintong;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-11
 */
public class VideoPullReportRequest {

    /**
     * 号码
     */
    @JsonProperty("mobile")
    private String mobile;

    /**
     *发送时间
     */
    @JsonProperty("sendtime")
    private LocalDateTime sendTime;
    /**
     * 状态报告时间
     */
    @JsonProperty("reporttime")
    private LocalDateTime reportTime;
    /**
     * 用户接收状态，2成功，3失败
     */
    @JsonProperty("errorcode")
    private String errorCode;
    /**
     * 底层网关给的状态
     */
    @JsonProperty("errordesc")
    private String errorDesc;
    /**
     * 用户提交系统生成的唯一id，也就是提交返回的taskId
     */
    @JsonProperty("msgid")
    private String msgId;
    /**
     * 用户提交的业务类型
     */
    @JsonProperty("svrtype")
    private String svrType;
    /**
     * 用户提交用户的流水号
     */
    @JsonProperty("custid")
    private String custId;
    /**
     * 用户提交用户自带的参数
     */
    @JsonProperty("exdata")
    private String exData;
    /**
     * 底层网关返回的唯一id
     */
    @JsonProperty("msgid_wg")
    private String msgId_wg;
    private String messageCenter_MsgId;

    public String getMessageCenter_MsgId() {
        return messageCenter_MsgId;
    }

    public void setMessageCenter_MsgId(String messageCenter_MsgId) {
        this.messageCenter_MsgId = messageCenter_MsgId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public LocalDateTime getReportTime() {
        return reportTime;
    }

    public void setReportTime(LocalDateTime reportTime) {
        this.reportTime = reportTime;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }

    public String getErrorDesc() {
        return errorDesc;
    }

    public void setErrorDesc(String errorDesc) {
        this.errorDesc = errorDesc;
    }

    public String getMsgId() {
        return msgId;
    }

    public void setMsgId(String msgId) {
        this.msgId = msgId;
    }

    public String getSvrType() {
        return svrType;
    }

    public void setSvrType(String svrType) {
        this.svrType = svrType;
    }

    public String getCustId() {
        return custId;
    }

    public void setCustId(String custId) {
        this.custId = custId;
    }

    public String getExData() {
        return exData;
    }

    public void setExData(String exData) {
        this.exData = exData;
    }

    public String getMsgId_wg() {
        return msgId_wg;
    }

    public void setMsgId_wg(String msgId_wg) {
        this.msgId_wg = msgId_wg;
    }
}
