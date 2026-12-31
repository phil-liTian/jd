package com.jd.mallcoo.sms.center.openapi20.contract.request.jdcloub;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-06-27
 */
public class PullReportRequest {
    private Long mallId;
    private  String phone;
    /**
     * 1成功0失败
     */
    private  int result;
    /**
     * 失败原因
     */
    private  String  resultMsg;
    /**
     * 发送批次号
     */
    private  String reqID;
    /**
     * 短信类型1 国内通知型，2国内营销型，3国际通知型，4国际营销型 5彩信
     */
    private   int  smsType;
    private  String extend;

    private String messageCenter_MsgId;
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern="yyyy-MM-dd HH:mm:ss")
    private LocalDateTime sendTime;
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern="yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime receiveTime;

    public String getMessageCenter_MsgId() {
        return messageCenter_MsgId;
    }

    public void setMessageCenter_MsgId(String messageCenter_MsgId) {
        this.messageCenter_MsgId = messageCenter_MsgId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getReqID() {
        return reqID;
    }

    public void setReqID(String reqID) {
        this.reqID = reqID;
    }

    public String getExtend() {
        return extend;
    }

    public void setExtend(String extend) {
        this.extend = extend;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public LocalDateTime getReceiveTime() {
        return receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
    }

    public int getResult() {
        return result;
    }

    public void setResult(int result) {
        this.result = result;
    }

    public String getResultMsg() {
        return resultMsg;
    }

    public void setResultMsg(String resultMsg) {
        this.resultMsg = resultMsg;
    }

    public int getSmsType() {
        return smsType;
    }

    public void setSmsType(int smsType) {
        this.smsType = smsType;
    }
}
