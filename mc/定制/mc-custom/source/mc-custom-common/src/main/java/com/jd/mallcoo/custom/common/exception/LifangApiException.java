package com.jd.mallcoo.custom.common.exception;

/**
 * 立方系统API异常类
 *
 * @author mallcoo
 */
public class LifangApiException extends RuntimeException {
    
    private int code;
    private String apiPath;
    private String requestParams;
    private int retryCount;

    public LifangApiException(int code, String message) {
        super(message);
        this.code = code;
    }

    public LifangApiException(String message) {
        super(message);
        this.code = 0;
    }

    public LifangApiException(int code, String message, String apiPath, String requestParams) {
        super(message);
        this.code = code;
        this.apiPath = apiPath;
        this.requestParams = requestParams;
    }

    public LifangApiException(int code, String message, String apiPath, String requestParams, int retryCount) {
        super(message);
        this.code = code;
        this.apiPath = apiPath;
        this.requestParams = requestParams;
        this.retryCount = retryCount;
    }

    public LifangApiException(int code, String message, Throwable cause) {
        super(message, cause);
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public String getApiPath() {
        return apiPath;
    }

    public String getRequestParams() {
        return requestParams;
    }

    public int getRetryCount() {
        return retryCount;
    }
}