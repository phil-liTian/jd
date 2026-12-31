package com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

/**
 * @author lxq
 * @date 2023-04-25
 */
public  class SmsNonstandard {
    /**
     * 最大帧
     */
    @Field("MaxFrame")
    @JsonProperty("MaxFrame")
    private int maxFrame ;
    /**
     * 最大播放时长
     */
    @Field("MaxDur")
    @JsonProperty("MaxDur")
    private int maxDur ;
    /**
     * 群发间隔符号 默认英文逗号(,)
     */
    @Field("MobileSpit")
    @JsonProperty("MobileSpit")
    private String mobileSpit ;

    /**
     * 最大发送手机数量
     */
    @Field("MaxMobiles")
    @JsonProperty("MaxMobiles")
    private int maxMobiles ;

    /**
     * 短信内容模板
     */
    @Field("SMSContentTemplate")
    @JsonProperty("SMSContentTemplate")
    private String smsContentTemplate ;

    /**
     * 彩信内容
     */
    @Field("MMSContentTemplate")
    @JsonProperty("MMSContentTemplate")
    private String mmsContentTemplate ;

    /**
     * 帧
     */
    @Field("MMSFrameTemplate")
    @JsonProperty("MMSFrameTemplate")
    private String mmsFrameTemplate ;

    /**
     * 第三方接口类型
     */
    @Field("SMSInterfaceType")
    @JsonProperty("SMSInterfaceType")
    private SMSInterfaceType smsInterfaceType ;
    /**
     * 提取结果路径
     */
    @Field("ResponsePath")
    @JsonProperty("ResponsePath")
    private String responsePath ;
    /**
     * 结果路径
     */
    @Field("ResultPath")
    @JsonProperty("ResultPath")
    private String resultPath ;
    /**
     * 正确结果
     */
    @Field("TrueResult")
    @JsonProperty("TrueResult")
    private String trueResult ;
    /**
     * 正确结果包含判断
     */
    @Field("TrueResultContain")
    @JsonProperty("TrueResultContain")
    private String trueResultContain ;
    /**
     * 异常路径
     */
    @Field("ExceptionPath")
    @JsonProperty("ExceptionPath")
    private String exceptionPath ;
    /**
     * WebService内容模板
     */
    @Field("WebServiceTemplate")
    @JsonProperty("WebServiceTemplate")
    private String webServiceTemplate ;
    /**
     * 内容类型
     */
    @Field("ContentType")
    @JsonProperty("ContentType")
    private String contentType ;
    /**
     * http内容编码方式
     */
    @Field("ContentEncoding")
    @JsonProperty("ContentEncoding")
    private String contentEncoding ;
    /**
     * 特殊内容编码
     */
    @Field("ContentEncodingOther")
    @JsonProperty("ContentEncodingOther")
    private String contentEncodingOther ;
    /**
     * Http UserAgent
     */
    @Field("UserAgent")
    @JsonProperty("UserAgent")
    private String userAgent ;

    /**
     * 自定义头
     */
    @Field("Headers")
    @JsonProperty("Headers")
    private String headers ;

    /**
     * Http协议编码
     */
    @Field("HttpEncoding")
    @JsonProperty("HttpEncoding")
    private String httpEncoding ;

    /**
     * 短信第三方接口参数
     */
    @Field("SmsNonstandardArgs")
    @JsonProperty("SmsNonstandardArgs")
    private List<SmsNonstandardArg> smsNonstandardArgs ;
    /**
     * 彩信第三方接口参数
     */
    @Field("MMSNonstandardArgs")
    @JsonProperty("MMSNonstandardArgs")
    private List<SmsNonstandardArg> mmsNonstandardArgs ;

    /**
     * 异常返回值判断方式
     * <option value="" selected="selected">相等</option>
     * <option value="Contain">包含</option>
     */
    @Field("WsExceptionType")
    @JsonProperty("WsExceptionType")
    private String wsExceptionType ;
    /**
     *短信第三方接口异常返回参数
     */
    @Field("WsExceptions")
    @JsonProperty("WsExceptions")
    private List<SmsNonstandardArg> wsExceptions ;


    /**
     * MsgId的地址
     */
    @Field("MsgIdPath")
    private  String msgIdPath;

    /// <summary>
    /// 无参构造函数
    /// </summary>
    public SmsNonstandard()
    {
        this.smsNonstandardArgs = new ArrayList<>();
        this.mmsNonstandardArgs =  new ArrayList<>();
        this.wsExceptions =  new ArrayList<>();
    }

    public String getMsgIdPath() {
        return msgIdPath;
    }

    public void setMsgIdPath(String msgIdPath) {
        this.msgIdPath = msgIdPath;
    }

    public String getWsExceptionType() {
        return wsExceptionType;
    }

    public void setWsExceptionType(String wsExceptionType) {
        this.wsExceptionType = wsExceptionType;
    }

    public int getMaxFrame() {
        return maxFrame;
    }

    public void setMaxFrame(int maxFrame) {
        this.maxFrame = maxFrame;
    }

    public int getMaxDur() {
        return maxDur;
    }

    public void setMaxDur(int maxDur) {
        this.maxDur = maxDur;
    }

    public String getMobileSpit() {
        return mobileSpit;
    }

    public void setMobileSpit(String mobileSpit) {
        this.mobileSpit = mobileSpit;
    }

    public int getMaxMobiles() {
        return maxMobiles;
    }

    public void setMaxMobiles(int maxMobiles) {
        this.maxMobiles = maxMobiles;
    }

    public String getSmsContentTemplate() {
        return smsContentTemplate;
    }

    public void setSmsContentTemplate(String smsContentTemplate) {
        this.smsContentTemplate = smsContentTemplate;
    }

    public String getMmsContentTemplate() {
        return mmsContentTemplate;
    }

    public void setMmsContentTemplate(String mmsContentTemplate) {
        this.mmsContentTemplate = mmsContentTemplate;
    }

    public String getMmsFrameTemplate() {
        return mmsFrameTemplate;
    }

    public void setMmsFrameTemplate(String mmsFrameTemplate) {
        this.mmsFrameTemplate = mmsFrameTemplate;
    }

    public SMSInterfaceType getSmsInterfaceType() {
        return smsInterfaceType;
    }

    public void setSmsInterfaceType(SMSInterfaceType smsInterfaceType) {
        this.smsInterfaceType = smsInterfaceType;
    }

    public String getResponsePath() {
        return responsePath;
    }

    public void setResponsePath(String responsePath) {
        this.responsePath = responsePath;
    }

    public String getResultPath() {
        return resultPath;
    }

    public void setResultPath(String resultPath) {
        this.resultPath = resultPath;
    }

    public String getTrueResult() {
        return trueResult;
    }

    public void setTrueResult(String trueResult) {
        this.trueResult = trueResult;
    }

    public String getTrueResultContain() {
        return trueResultContain;
    }

    public void setTrueResultContain(String trueResultContain) {
        this.trueResultContain = trueResultContain;
    }

    public String getExceptionPath() {
        return exceptionPath;
    }

    public void setExceptionPath(String exceptionPath) {
        this.exceptionPath = exceptionPath;
    }

    public String getWebServiceTemplate() {
        return webServiceTemplate;
    }

    public void setWebServiceTemplate(String webServiceTemplate) {
        this.webServiceTemplate = webServiceTemplate;
    }

    public String getContentType() {
        return contentType;
    }

    public void setContentType(String contentType) {
        this.contentType = contentType;
    }

    public String getContentEncoding() {
        return contentEncoding;
    }

    public void setContentEncoding(String contentEncoding) {
        this.contentEncoding = contentEncoding;
    }

    public String getContentEncodingOther() {
        return contentEncodingOther;
    }

    public void setContentEncodingOther(String contentEncodingOther) {
        this.contentEncodingOther = contentEncodingOther;
    }

    public String getUserAgent() {
        return userAgent;
    }

    public void setUserAgent(String userAgent) {
        this.userAgent = userAgent;
    }

    public String getHeaders() {
        return headers;
    }

    public void setHeaders(String headers) {
        this.headers = headers;
    }

    public String getHttpEncoding() {
        return httpEncoding;
    }

    public void setHttpEncoding(String httpEncoding) {
        this.httpEncoding = httpEncoding;
    }

    public List<SmsNonstandardArg> getSmsNonstandardArgs() {
        return smsNonstandardArgs;
    }

    public void setSmsNonstandardArgs(List<SmsNonstandardArg> smsNonstandardArgs) {
        this.smsNonstandardArgs = smsNonstandardArgs;
    }

    public List<SmsNonstandardArg> getMmsNonstandardArgs() {
        return mmsNonstandardArgs;
    }

    public void setMmsNonstandardArgs(List<SmsNonstandardArg> mmsNonstandardArgs) {
        this.mmsNonstandardArgs = mmsNonstandardArgs;
    }

    public List<SmsNonstandardArg> getWsExceptions() {
        return wsExceptions;
    }

    public void setWsExceptions(List<SmsNonstandardArg> wsExceptions) {
        this.wsExceptions = wsExceptions;
    }


}
