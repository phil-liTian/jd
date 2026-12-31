package com.jd.mallcoo.open.model.mongo.open.ext.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.FieldType;

import java.time.LocalDateTime;

/**
 * 接口日志
 *
 * @author zhangzhiheng19
 */
@Document(collection = "APILog")
public class ApiLog {

    /**
     * 主键ID
     */
    @Id
    @Field(name = "_id", targetType = FieldType.OBJECT_ID)
    private String id;

    /**
     * 接口名称
     */
    @Field("APIName")
    private String apiName;

    /**
     * 应用ID
     */
    @Field("AppID")
    private String appId;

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
     * 追踪ID【请求进入时生成的日志ID】
     */
    @Field("TraceID")
    private String traceId;

    /**
     * 请求内容
     */
    @Field("RequestJson")
    private String requestJson;

    /**
     * 返回内容
     */
    @Field("ResponseJson")
    private String responseJson;

    /**
     * 请求时间
     */
    @Field("RequestTime")
    private LocalDateTime requestTime;

    /**
     * 响应时间
     */
    @Field("ResponseTime")
    private LocalDateTime responseTime;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getTimeStampStr() {
        return timeStampStr;
    }

    public void setTimeStampStr(String timeStampStr) {
        this.timeStampStr = timeStampStr;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getTraceId() {
        return traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }

    public String getRequestJson() {
        return this.requestJson;
    }

    public void setRequestJson(String requestJson) {
        this.requestJson = requestJson;
    }

    public String getResponseJson() {
        return this.responseJson;
    }

    public void setResponseJson(String responseJson) {
        this.responseJson = responseJson;
    }

    public LocalDateTime getRequestTime() {
        return this.requestTime;
    }

    public void setRequestTime(LocalDateTime requestTime) {
        this.requestTime = requestTime;
    }

    public LocalDateTime getResponseTime() {
        return this.responseTime;
    }

    public void setResponseTime(LocalDateTime responseTime) {
        this.responseTime = responseTime;
    }
}
