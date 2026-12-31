package com.jd.mallcoo.sms.center.service.contract.request;

import java.util.ArrayList;
import java.util.List;

/**
 * @author lxq
 * @date 2023-05-24
 */
public class HttpReturn {
    /// <summary>
    /// 接收消息的手机号码
    /// </summary>
    private String mobile ;

    /// <summary>
    /// 要发送的短信
    /// </summary>
    private String content ;

    /// <summary>
    /// 请求的URL
    /// </summary>
    private String url ;

    /// <summary>
    /// 请求的消息
    /// </summary>
    private String request ;

    /// <summary>
    /// 返回的消息
    /// </summary>
    private String response ;

    /// <summary>
    /// 请求的参数
    /// </summary>
    private List<String> requestObj ;

    /// <summary>
    ///  访问方式
    /// </summary>
    private String method ;

    /// <summary>
    /// 是否成功
    /// </summary>
    private boolean isSuccess ;

    /// <summary>
    /// 异常
    /// </summary>
    private Exception exception ;

    private boolean hasException;

    private  boolean hasThirdException;

    /// <summary>
    /// 异常信息
    /// </summary>
    private String error;

    /// <summary>
    /// mallID
    /// </summary>
    private long mallId ;

    /**
     * 请求时间
     */
    private long mills ;
    /**
     * 第三方返回的msgId
     */
    private String thirdMsgId;

    /**
     * 原始手机号
     */
    private String originalMobile;

    public String getThirdMsgId() {
        return thirdMsgId;
    }

    public void setThirdMsgId(String thirdMsgId) {
        this.thirdMsgId = thirdMsgId;
    }

    public boolean isHasThirdException() {
        return hasThirdException;
    }

    public void setHasThirdException(boolean hasThirdException) {
        this.hasThirdException = hasThirdException;
    }

    public long getMills() {
        return mills;
    }

    public void setMills(long mills) {
        this.mills = mills;
    }
    public HttpReturn()
    {
       this.isSuccess= true;
       this.requestObj = new ArrayList<>();
    }
    public  HttpReturn(String method, String url,String content, long mallId, String mobile){
        this.isSuccess= true;
        this.requestObj = new ArrayList<>();
        this.method=method;
        this.url=url;
        this.content=content;
        this.mallId=mallId;
        this.mobile=mobile;
        this.hasException=false;
        this.hasThirdException=false;
    }
    public  HttpReturn(String method, String url,String content, long mallId, String mobile,String originalMobile){
        this.isSuccess= true;
        this.requestObj = new ArrayList<>();
        this.method=method;
        this.url=url;
        this.content=content;
        this.mallId=mallId;
        this.mobile=mobile;
        this.hasException=false;
        this.hasThirdException=false;
        this.originalMobile=originalMobile;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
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

    public List<String> getRequestObj() {
        return requestObj;
    }

    public void setRequestObj(List<String> requestObj) {
        this.requestObj = requestObj;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public boolean isSuccess() {
        return isSuccess;
    }

    public void setSuccess(boolean success) {
        isSuccess = success;
    }

    public Exception getException() {
        return exception;
    }

    public void setException(Exception exception) {
        this.exception = exception;
    }

    public String getError() {
        if (this.exception != null)
        {
            return this.exception.getMessage();
        }
        else
        {
            return "";
        }
    }

    public void setError(String error) {
        this.error = error;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public boolean isHasException() {
        return hasException;
    }

    public void setHasException(boolean hasException) {
        this.hasException = hasException;
    }
}
