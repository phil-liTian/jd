package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 回调/通知接口日志
 * @author zhangzhiheng19
 */
@Document(collection = "ApiReactionLog")
public class ApiReactionLog {

    /**
     * 主键
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 关联id
     */
    @Field("RefId")
    private long refId;

    /**
     * 请求类型 0-回调 1-通知
     */
    @Field("Type")
    private int type;

    /**
     * 源系统身份标识
     */
    @Field("SourceSystem")
    private String sourceSystem;

    /**
     * 通知Code
     */
    @Field("NotifyCode")
    private String notifyCode;

    /**
     * 状态 0-失败 1-成功
     */
    @Field("Status")
    private int status;

    /**
     * 应用ID
     */
    @Field("AppID")
    private String appId;

    /**
     * 追踪ID【请求进入时生成的日志ID】
     */
    @Field("TraceID")
    private String traceId;


    /**
     * 业务系统发给第三方的json请求数据(未加密)
     */
    @Field("RequestJson")
    private String requestJson;

    /**
     * 开放平台发给第三方的请求数据(加密后)
     */
    @Field("CipherJson")
    private String cipherJson;

    /**
     * 公钥
     */
    @Field("PublicKey")
    private String publicKey;

    /**
     * 时间戳(格式yyyyMMddHHmmss)
     */
    @Field("TimeStamp")
    private String timeStampStr;

    /**
     * 签名字符串
     */
    @Field("Sign")
    private String sign;

    /**
     * 第三方响应数据
     */
    @Field("ResponseJson")
    private String responseJson;

    /**
     * 异常描述
     */
    @Field("ExceptionDesc")
    private String exceptionDesc;

    /**
     * 请求发送时间 格式 yyyy-MM-dd HH:mm:ss.SS
     */
    @Field("RequestTime")
    private LocalDateTime requestTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public String getRequestJson() {
        return requestJson;
    }

    public void setRequestJson(String requestJson) {
        this.requestJson = requestJson;
    }

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getRefId() {
        return this.refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getResponseJson() {
        return this.responseJson;
    }

    public void setResponseJson(String responseJson) {
        this.responseJson = responseJson;
    }

    public String getExceptionDesc() {
        return this.exceptionDesc;
    }

    public void setExceptionDesc(String exceptionDesc) {
        this.exceptionDesc = exceptionDesc;
    }

    public LocalDateTime getCreateTime() {
        return this.createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getCipherJson() {
        return this.cipherJson;
    }

    public void setCipherJson(String cipherJson) {
        this.cipherJson = cipherJson;
    }

    public LocalDateTime getRequestTime() {
        return this.requestTime;
    }

    public void setRequestTime(LocalDateTime requestTime) {
        this.requestTime = requestTime;
    }

    public String getPublicKey() {
        return this.publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getTimeStampStr() {
        return this.timeStampStr;
    }

    public void setTimeStampStr(String timeStampStr) {
        this.timeStampStr = timeStampStr;
    }

    public String getSign() {
        return this.sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getAppId() {
        return this.appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getTraceId() {
        return this.traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }

    public String getSourceSystem() {
        return this.sourceSystem;
    }

    public void setSourceSystem(String sourceSystem) {
        this.sourceSystem = sourceSystem;
    }

    public String getNotifyCode() {
        return this.notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }
}
