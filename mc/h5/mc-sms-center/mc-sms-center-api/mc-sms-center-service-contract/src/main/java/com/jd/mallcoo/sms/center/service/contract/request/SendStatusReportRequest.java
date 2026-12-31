package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-07-29
 */
public class SendStatusReportRequest{
    /**
     * 供应商
     */
    @JsonProperty("Supplier")
    private String supplier;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 1通知型，2营销 3:视频彩信
     */
    private  int type;

    /**
     *消息ID(发送消息第三方返回的ID)
     */
    @JsonProperty("ThirdMsgId")
    private String thirdMsgId;
    /**
     * 自定义编号（发送消息传给第三方的参数）
     */
    @JsonProperty("UID")
    private  String uid;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 下发短信计费条数，纯数字
     */
    @JsonProperty("Length")
    private int length;
    /**
     * 是否成功
     */
    @JsonProperty("Success")
    private  boolean success;
    /**
     * 错误提示
     */
    @JsonProperty("ErrorMessage")
    private String errorMessage;

    /**
     * 服务商接收到消息的时间
     * 京东云短信-接收京东云推送的时间
     * 创蓝-253 平台收到运营商回复状态报告的时间
     */
    @JsonProperty("ReceiveTime")
    private  LocalDateTime receiveTime;
    /**
     * 第三方传过来的数据
     */
    @JsonProperty("ThirdParameter")
    private String thirdParameter;

    public String getThirdParameter() {
        return thirdParameter;
    }

    public void setThirdParameter(String thirdParameter) {
        this.thirdParameter = thirdParameter;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getThirdMsgId() {
        return thirdMsgId;
    }

    public void setThirdMsgId(String thirdMsgId) {
        this.thirdMsgId = thirdMsgId;
    }

    public String getUid() {
        return uid;
    }

    public void setUid(String uid) {
        this.uid = uid;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getLength() {
        return length;
    }

    public void setLength(int length) {
        this.length = length;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getErrorMessage() {
        return errorMessage;
    }

    public void setErrorMessage(String errorMessage) {
        this.errorMessage = errorMessage;
    }

    public LocalDateTime getReceiveTime() {
        return receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
    }
}
