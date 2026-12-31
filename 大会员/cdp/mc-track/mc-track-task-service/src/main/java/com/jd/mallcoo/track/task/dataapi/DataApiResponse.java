package com.jd.mallcoo.track.task.dataapi;

/**
 * 数据接入响应
 */
public class DataApiResponse {
    /**
     * 状态码 1=成功，0=失败
     */
    private int code;

    /**
     * 异常信息
     */
    private String message;

    /**
     * 链路追踪ID
     */
    private String traceID;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }
}
