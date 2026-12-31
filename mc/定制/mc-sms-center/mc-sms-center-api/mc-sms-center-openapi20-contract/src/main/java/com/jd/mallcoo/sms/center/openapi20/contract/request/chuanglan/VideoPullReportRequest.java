package com.jd.mallcoo.sms.center.openapi20.contract.request.chuanglan;

/**
 * @author liuxiaoqing45
 * @date 2024-08-23
 */
public class VideoPullReportRequest{
    /**
     * 用户编号 该字段已无效
     */
    private  String accountId;
    /**
     * 批次号
     */
    private  String  batchId;
    /**
     * 错误代码
     */
    private  String clErrorCode;
    /**
     * 状态报告返回时间
     */
    private  long createTime;
    /**
     * 1 成功 2 失败
     */
    private  String deliveryStatus;
    /**
     * 当前消息唯一标识 该字段已无效
     */
    private  String msgId;
    /**
     * 手机号码
     */
    private  String phone;

    /**
     * 提交号
     */
    private  String submitNo;

    private String messageCenter_MsgId;

    public String getMessageCenter_MsgId() {
        return messageCenter_MsgId;
    }

    public void setMessageCenter_MsgId(String messageCenter_MsgId) {
        this.messageCenter_MsgId = messageCenter_MsgId;
    }

    public String getAccountId() {
        return accountId;
    }

    public void setAccountId(String accountId) {
        this.accountId = accountId;
    }

    public String getBatchId() {
        return batchId;
    }

    public void setBatchId(String batchId) {
        this.batchId = batchId;
    }

    public String getClErrorCode() {
        return clErrorCode;
    }

    public void setClErrorCode(String clErrorCode) {
        this.clErrorCode = clErrorCode;
    }

    public long getCreateTime() {
        return createTime;
    }

    public void setCreateTime(long createTime) {
        this.createTime = createTime;
    }

    public String getDeliveryStatus() {
        return deliveryStatus;
    }

    public void setDeliveryStatus(String deliveryStatus) {
        this.deliveryStatus = deliveryStatus;
    }

    public String getMsgId() {
        return msgId;
    }

    public void setMsgId(String msgId) {
        this.msgId = msgId;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getSubmitNo() {
        return submitNo;
    }

    public void setSubmitNo(String submitNo) {
        this.submitNo = submitNo;
    }
}
