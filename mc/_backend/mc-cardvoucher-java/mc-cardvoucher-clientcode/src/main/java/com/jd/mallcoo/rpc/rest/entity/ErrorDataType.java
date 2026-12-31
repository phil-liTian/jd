package com.jd.mallcoo.rpc.rest.entity;

/**
 * 错误数据类型
 * 从 mc-common-entity 迁移，消除 classpath 冲突
 */
public class ErrorDataType {

    private String message;
    private String errorCode;
    private String stackTrace;

    public ErrorDataType() {
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }

    public String getStackTrace() {
        return stackTrace;
    }

    public void setStackTrace(String stackTrace) {
        this.stackTrace = stackTrace;
    }
}
