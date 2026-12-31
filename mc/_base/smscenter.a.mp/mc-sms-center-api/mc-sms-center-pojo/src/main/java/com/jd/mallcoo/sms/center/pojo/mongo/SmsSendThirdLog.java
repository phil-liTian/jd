package com.jd.mallcoo.sms.center.pojo.mongo;

import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author lxq
 * @date 2023-05-25
 * 调用第三方日志
 */
@Document(collection = "SmsSendThirdLog")
public  class SmsSendThirdLog extends BaseStringEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile ;
    /**
     * 项目ID
     */
    @Field(DBConst.MAll_ID)
    private long mallId ;
    /**
     * 请求时间
     */
    @Field("Mills")
    private long mills ;
    /**
     *请求链接
     */
    @Field("Url")
    private String url ;
    /**
     * 请求体
     */
    @Field("Request")
    private String request ;
    /**
     *返回值
     * 过长会截断
     */
    @Field("Response")
    private String response ;
    /**
     * 请求方式，post   or   get
     */
    @Field("Method")
    private String method ;
    /**
     * 是否成功
     */
    @Field("IsSuccess")
    private boolean hasSuccess ;
    /**
     * 异常
     */
    @Field("Exception")
    private String exception ;
    /**
     *消息内容
     */
    @Field("Content")
    private String content ;
    /**
     * 时间
     */
    @Field("Timestamp")
    private LocalDateTime timestamp ;
    /**
     * 账号id
     */
    @Field("UserId")
    private String userId ;
    /**
     * 密码
     */
    @Field("Password")
    private String password ;
    /**
     * 供应商
     */
    @Field("Supplier")
    private String supplier ;
    /**
     *发送类型
     */
    @Field("SmsSendType")
    private String smsSendType ;
    /**
     * 签名
     */
    @Field("Sign")
    private String sign ;
    /**
     * 所属
     */
    @Field("Owner")
    private String owner ;
    /**
     *短信类型
     */
    @Field("SmsType")
    private String smsType ;

    /**
     * TracingId
     */
    @Field("TracingId")
    private String tracingId;

    /**
     * 发送状态
     */
    @Field("SendStatus")
    private SendStatusEnum sendStatus;

    public SendStatusEnum getSendStatus() {
        return sendStatus;
    }

    public void setSendStatus(SendStatusEnum sendStatus) {
        this.sendStatus = sendStatus;
    }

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

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getSmsSendType() {
        return smsSendType;
    }

    public void setSmsSendType(String smsSendType) {
        this.smsSendType = smsSendType;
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
