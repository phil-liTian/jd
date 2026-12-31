package com.jd.mallcoo.sms.center.openapi20.contract.request.chuanglan;

/**
 * @author liuxiaoqing45
 * @date 2024-06-25
 */
public class PullReportRequest {

    private String  mallId;
    private String receiver;

    private String pswd;

    private String msgid;

    private String reportTime;

    private  String mobile;

    private String status;

    private  String notifyTime;

    private String statusDesc;

    private String uid;

    private  int length;

    private String messageCenter_MsgId;

    public String getMessageCenter_MsgId() {
        return messageCenter_MsgId;
    }

    public void setMessageCenter_MsgId(String messageCenter_MsgId) {
        this.messageCenter_MsgId = messageCenter_MsgId;
    }

    public String getMallId() {
        return mallId;
    }

    public void setMallId(String mallId) {
        this.mallId = mallId;
    }

    public String getReceiver() {
        return receiver;
    }

    public void setReceiver(String receiver) {
        this.receiver = receiver;
    }

    public String getPswd() {
        return pswd;
    }

    public void setPswd(String pswd) {
        this.pswd = pswd;
    }

    public String getMsgid() {
        return msgid;
    }

    public void setMsgid(String msgid) {
        this.msgid = msgid;
    }

    public String getReportTime() {
        return reportTime;
    }

    public void setReportTime(String reportTime) {
        this.reportTime = reportTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getNotifyTime() {
        return notifyTime;
    }

    public void setNotifyTime(String notifyTime) {
        this.notifyTime = notifyTime;
    }

    public String getStatusDesc() {
        return statusDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    public String getUid() {
        return uid;
    }

    public void setUid(String uid) {
        this.uid = uid;
    }

    public int getLength() {
        return length;
    }

    public void setLength(int length) {
        this.length = length;
    }
}
