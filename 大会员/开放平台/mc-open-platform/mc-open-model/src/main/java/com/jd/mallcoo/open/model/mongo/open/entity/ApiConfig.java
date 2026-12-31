package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "ApiConfig")
public class ApiConfig extends EntityBase {

    // 业务ID
    @Field("BizID")
    private Integer bizId;

    // 业务
    @Field("BizName")
    private String bizName;

    // 使用属性 1：标准；2：定制
    @Field("UseType")
    private Integer useType;

    // 接口名称
    @Field("APIName")
    private String apiName;

    // 接口描述
    @Field("Desc")
    private String Desc;

    // 内部接口地址
    @Field("InnerApiUrl")
    private String innerApiUrl;

    // 内部接口版本
    @Field("InnerApiVersion")
    private String innerApiVersion;

    // 外部请求地址 域名+BizPath+VersionPath+ActPath
    @Field("ApiUrl")
    private String apiUrl;

    // 业务路径
    @Field("BizPath")
    private String bizPath;

    // 版本路径
    @Field("VersionPath")
    private String versionPath;

    // 接口名路径
    @Field("ActPath")
    private String actPath;

    // 请求类型 1:Post;2:Get
    @Field("RequestType")
    private Integer requestType;

    // 参数类型 1:Json
    @Field("ParamType")
    private Integer paramType;

    // 数据格式
    @Field("ContentType")
    private String contentType;

    // 请求示例
    @Field("RequestStr")
    private String requestStr;

    // 返回示例
    @Field("ReturnStr")
    private String returnStr;

    // 异常示例
    @Field("ExceptionStr")
    private String exceptionStr;

    // 备注
    @Field("Remark")
    private String remark;

    // 发布时间
    @Field("PublishTime")
    private LocalDateTime publishTime;

    // 超时时间
    @Field("ReadTimeout")
    private Integer readTimeout;

    // 文档中心id
    @Field("DocId")
    private Long docId;

    // 关联配置表ID
    @Field("RefConfigID")
    private Long refConfigID;

    // 是否展示 热更新数据默认展示已上线的那条，其它的隐藏；点击热更新记录再显示出所有历史版本
    @Field("HideFlag")
    private Boolean hideFlag;

    // 热更新时原数据禁止编辑以及再次点击热更新
    @Field("LimitEditFlag")
    private Boolean limitEditFlag;

    // 首次上线时间
    @Field("FirstOnlineTime")
    private LocalDateTime firstOnlineTime;

    // 热更新时原数据对应的版本号字段
    @Field("OriginalVersionPath")
    private String originalVersionPath;

    //接口来源 1猫酷内部 2魔方开放平台
    @Field("Source")
    private  Integer source;

    //方法名
    @Field("Method")
    private  String method;

    /**
     * 是否存在回调
     */
    @Field("IsNeedCallback")
    private boolean isNeedCallback;

    /**
     * 回调场景
     */
    @Field("CallbackDesc")
    private String callbackDesc;

    /**
     * 回调消息体解密后示例
     */
    @Field("DecryptDesc")
    private String decryptDesc;

    public String getCallbackDesc() {
        return callbackDesc;
    }

    public void setCallbackDesc(String callbackDesc) {
        this.callbackDesc = callbackDesc;
    }

    public String getDecryptDesc() {
        return decryptDesc;
    }

    public void setDecryptDesc(String decryptDesc) {
        this.decryptDesc = decryptDesc;
    }

    public boolean getIsNeedCallback() {
        return this.isNeedCallback;
    }

    public void setIsNeedCallback(boolean needCallback) {
        this.isNeedCallback = needCallback;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public Integer getBizId() {
        return bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public String getBizName() {
        return bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public String getInnerApiUrl() {
        return innerApiUrl;
    }

    public void setInnerApiUrl(String innerApiUrl) {
        this.innerApiUrl = innerApiUrl;
    }

    public String getInnerApiVersion() {
        return innerApiVersion;
    }

    public void setInnerApiVersion(String innerApiVersion) {
        this.innerApiVersion = innerApiVersion;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getBizPath() {
        return bizPath;
    }

    public void setBizPath(String bizPath) {
        this.bizPath = bizPath;
    }

    public String getVersionPath() {
        return versionPath;
    }

    public void setVersionPath(String versionPath) {
        this.versionPath = versionPath;
    }

    public String getActPath() {
        return actPath;
    }

    public void setActPath(String actPath) {
        this.actPath = actPath;
    }

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public Integer getParamType() {
        return paramType;
    }

    public void setParamType(Integer paramType) {
        this.paramType = paramType;
    }

    public String getContentType() {
        return contentType;
    }

    public void setContentType(String contentType) {
        this.contentType = contentType;
    }

    public String getRequestStr() {
        return requestStr;
    }

    public void setRequestStr(String requestStr) {
        this.requestStr = requestStr;
    }

    public String getReturnStr() {
        return returnStr;
    }

    public void setReturnStr(String returnStr) {
        this.returnStr = returnStr;
    }

    public String getExceptionStr() {
        return exceptionStr;
    }

    public void setExceptionStr(String exceptionStr) {
        this.exceptionStr = exceptionStr;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getPublishTime() {
        return publishTime;
    }

    public void setPublishTime(LocalDateTime publishTime) {
        this.publishTime = publishTime;
    }

    public Integer getReadTimeout() {
        return readTimeout;
    }

    public void setReadTimeout(Integer readTimeout) {
        this.readTimeout = readTimeout;
    }

    public Long getDocId() {
        return docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }

    public Boolean getHideFlag() {
        return hideFlag;
    }

    public void setHideFlag(Boolean hideFlag) {
        this.hideFlag = hideFlag;
    }

    public LocalDateTime getFirstOnlineTime() {
        return firstOnlineTime;
    }

    public void setFirstOnlineTime(LocalDateTime firstOnlineTime) {
        this.firstOnlineTime = firstOnlineTime;
    }

    public Boolean getLimitEditFlag() {
        return limitEditFlag;
    }

    public void setLimitEditFlag(Boolean limitEditFlag) {
        this.limitEditFlag = limitEditFlag;
    }

    public String getOriginalVersionPath() {
        return originalVersionPath;
    }

    public void setOriginalVersionPath(String originalVersionPath) {
        this.originalVersionPath = originalVersionPath;
    }

    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }
}
