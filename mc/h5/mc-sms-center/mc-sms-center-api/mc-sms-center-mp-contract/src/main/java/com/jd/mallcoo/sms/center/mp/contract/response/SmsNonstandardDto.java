package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;

import java.util.List;

/**
 * @author lxq
 * @date 2023-05-22
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class SmsNonstandardDto {
    /**
     * 最大帧
     */
    @JsonProperty("MaxFrame")
    private int maxFrame ;
    /**
     * 最大播放时长
     */
    @JsonProperty("MaxDur")
    private int maxDur ;
    /**
     * 群发间隔符号 默认英文逗号(,)
     */
    @JsonProperty("MobileSpit")
    private String mobileSpit ;

    /**
     * 最大发送手机数量
     */
    @JsonProperty("MaxMobiles")
    private int maxMobiles ;

    /**
     * 短信内容模板
     */
    @JsonProperty("SMSContentTemplate")
    private String smsContentTemplate ;

    /**
     * 彩信内容
     */
    @JsonProperty("MMSContentTemplate")
    private String mmsContentTemplate ;

    /**
     * 帧
     */
    @JsonProperty("MMSFrameTemplate")
    private String mmsFrameTemplate ;

    /**
     * 第三方接口类型
     */
    @JsonProperty("SMSInterfaceType")
    @JsonEnum
    private SMSInterfaceType smsInterfaceType ;
    /**
     * 提取结果路径
     */
    @JsonProperty("ResponsePath")
    private String responsePath ;
    /**
     * 结果路径
     */
    @JsonProperty("ResultPath")
    private String resultPath ;
    /**
     * 正确结果
     */
    @JsonProperty("TrueResult")
    private String trueResult ;
    /**
     * 正确结果包含判断
     */
    @JsonProperty("TrueResultContain")
    private String trueResultContain ;
    /**
     * 异常路径
     */
    @JsonProperty("ExceptionPath")
    private String exceptionPath ;
    /**
     * WebService内容模板
     */
    @JsonProperty("WebServiceTemplate")
    private String webServiceTemplate ;
    /**
     * 内容类型
     */
    @JsonProperty("ContentType")
    private String contentType ;
    /**
     * http内容编码方式
     */
    @JsonProperty("ContentEncoding")
    private String contentEncoding ;
    /**
     * 特殊内容编码
     */
    @JsonProperty("ContentEncodingOther")
    private String contentEncodingOther ;
    /**
     * Http UserAgent
     */
    @JsonProperty("UserAgent")
    private String userAgent ;

    /**
     * 自定义头
     */
    @JsonProperty("Headers")
    private String headers ;

    /**
     * Http协议编码
     */
    @JsonProperty("HttpEncoding")
    private String httpEncoding ;

    /**
     * 短信第三方接口参数
     */
    @JsonProperty("SmsNonstandardArgs")
    private List<SmsNonstandardArgDto> smsNonstandardArgs ;
    /**
     * 彩信第三方接口参数
     */
    @JsonProperty("MMSNonstandardArgs")
    private List<SmsNonstandardArgDto> mmsNonstandardArgs ;

    /**
     *短信第三方接口异常返回参数
     */
    @JsonProperty("WsExceptions")
    private List<SmsNonstandardArgDto> wsExceptions ;
    /**
     * 异常返回值判断方式
     */
    @JsonProperty("WSExceptionType")
    private String wsExceptionType ;
    /**
     * MsgId的地址
     */
    @JsonProperty("MsgIdPath")
    private  String msgIdPath;

    public String getMsgIdPath() {
        return msgIdPath;
    }

    public void setMsgIdPath(String msgIdPath) {
        this.msgIdPath = msgIdPath;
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

    public List<SmsNonstandardArgDto> getSmsNonstandardArgs() {
        return smsNonstandardArgs;
    }

    public void setSmsNonstandardArgs(List<SmsNonstandardArgDto> smsNonstandardArgs) {
        this.smsNonstandardArgs = smsNonstandardArgs;
    }

    public List<SmsNonstandardArgDto> getMmsNonstandardArgs() {
        return mmsNonstandardArgs;
    }

    public void setMmsNonstandardArgs(List<SmsNonstandardArgDto> mmsNonstandardArgs) {
        this.mmsNonstandardArgs = mmsNonstandardArgs;
    }

    public List<SmsNonstandardArgDto> getWsExceptions() {
        return wsExceptions;
    }

    public void setWsExceptions(List<SmsNonstandardArgDto> wsExceptions) {
        this.wsExceptions = wsExceptions;
    }

    public String getWsExceptionType() {
        return wsExceptionType;
    }

    public void setWsExceptionType(String wsExceptionType) {
        this.wsExceptionType = wsExceptionType;
    }
}
