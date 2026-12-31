package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.BaseDTO;

import java.time.LocalDateTime;

/**
 * @author lxq
 * @date 2023-05-26
 */
public class SmsSendThirdLogDto extends BaseDTO {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile ;
    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 请求时间
     */
    @JsonProperty("Mills")
    private long mills ;
    /**
     *请求链接
     */
    @JsonProperty("Url")
    private String url ;
    /**
     * 请求体
     */
    @JsonProperty("Request")
    private String request ;
    /**
     *返回值
     * 过长会截断
     */
    @JsonProperty("Response")
    private String response ;
    /**
     * 请求方式，post   or   get
     */
    @JsonProperty("Method")
    private String method ;
    /**
     * 是否成功
     */
    @JsonProperty("IsSuccess")
    private boolean hasSuccess ;
    /**
     * 异常
     */
    @JsonProperty("Exception")
    private String exception ;
    /**
     *消息内容
     */
    @JsonProperty("Content")
    private String content ;
    /**
     * 时间
     */
    @JsonProperty("Timestamp")
    private LocalDateTime timestamp ;
    /**
     * 账号id
     */
    @JsonProperty("UserId")
    private String userId ;
    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password ;
    /**
     * 供应商
     */
    @JsonProperty("Supplier")
    private String supplier ;
    /**
     *发送类型
     */
    @JsonProperty("SmsSendType")
    private String smsSendType ;
    /**
     * 签名
     */
    @JsonProperty("Sign")
    private String sign ;
    /**
     * 所属
     */
    @JsonProperty("Owner")
    private String owner ;
    /**
     *短信类型
     */
    @JsonProperty("SmsType")
    private String smsType ;
    /**
     * TracingId
     */
    @JsonProperty("TracingId")
    private String tracingId;
    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getMills() {
        return mills;
    }

    public void setMills(long mills) {
        this.mills = mills;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getRequest() {
        return request;
    }

    public void setRequest(String request) {
        this.request = request;
    }

    public String getResponse() {
        return response;
    }

    public void setResponse(String response) {
        this.response = response;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public boolean isHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
    }

    public String getException() {
        return exception;
    }

    public void setException(String exception) {
        this.exception = exception;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public LocalDateTime getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(LocalDateTime timestamp) {
        this.timestamp = timestamp;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getSupplier() {
        return supplier;
    }

    public void setSupplier(String supplier) {
        this.supplier = supplier;
    }

    public String getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(String smsSendType) {
        this.smsSendType = smsSendType;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getOwner() {
        return owner;
    }

    public void setOwner(String owner) {
        this.owner = owner;
    }

    public String getSmsType() {
        return smsType;
    }

    public void setSmsType(String smsType) {
        this.smsType = smsType;
    }

    public String getTracingId() {
        return tracingId;
    }

    public void setTracingId(String tracingId) {
        this.tracingId = tracingId;
    }
}
