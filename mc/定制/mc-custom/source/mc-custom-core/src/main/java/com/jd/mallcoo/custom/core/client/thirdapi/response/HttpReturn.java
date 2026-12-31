package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class HttpReturn {
    /**
     * MallID
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 访问的接口
     */
    @JsonProperty("Method")
    private String method;

    /**
     * 请求的URL
     */
    @JsonProperty("Url")
    private String url;

    /**
     * 请求的消息
     */
    @JsonProperty("Request")
    private String request;

    /**
     * 返回的消息
     */
    @JsonProperty("Response")
    private String response;

    /**
     * 请求的参数
     */
    @JsonProperty("RequestObjs")
    private List<String> requestObjs;

    /**
     * 访问方式
     */
    @JsonProperty("HttpMethod")
    private String httpMethod;

    /**
     * 是否成功
     */
    @JsonProperty("IsSuccess")
    private Boolean hasSuccess;

    /**
     * 异常
     */
    @JsonProperty("Exception")
    private String exception;

    /**
     * 异常信息
     */
    @JsonProperty("ExceptionMessage")
    private String exceptionMessage;

    /**
     * 消息类型
     */
    @JsonProperty("HttpMessageType")
    private String httpMessageType;

    /**
     * 待加解密信息
     */
    @JsonProperty("ResponseEncrypt")
    private String responseEncrypt;

    /**
     * 待加解密信息
     */
    @JsonProperty("RequestEncrypt")
    private String requestEncrypt;

    /**
     * 返回状态
     */
    @JsonProperty("StatusCode")
    private Integer statusCode;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Boolean getHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(Boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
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

    public List<String> getRequestObjs() {
        return requestObjs;
    }

    public void setRequestObjs(List<String> requestObjs) {
        this.requestObjs = requestObjs;
    }

    public String getHttpMethod() {
        return httpMethod;
    }

    public void setHttpMethod(String httpMethod) {
        this.httpMethod = httpMethod;
    }


    public String getException() {
        return exception;
    }

    public void setException(String exception) {
        this.exception = exception;
    }

    public String getExceptionMessage() {
        return exceptionMessage;
    }

    public void setExceptionMessage(String exceptionMessage) {
        this.exceptionMessage = exceptionMessage;
    }

    public String getHttpMessageType() {
        return httpMessageType;
    }

    public void setHttpMessageType(String httpMessageType) {
        this.httpMessageType = httpMessageType;
    }

    public String getResponseEncrypt() {
        return responseEncrypt;
    }

    public void setResponseEncrypt(String responseEncrypt) {
        this.responseEncrypt = responseEncrypt;
    }

    public String getRequestEncrypt() {
        return requestEncrypt;
    }

    public void setRequestEncrypt(String requestEncrypt) {
        this.requestEncrypt = requestEncrypt;
    }

    public Integer getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(Integer statusCode) {
        this.statusCode = statusCode;
    }
}
