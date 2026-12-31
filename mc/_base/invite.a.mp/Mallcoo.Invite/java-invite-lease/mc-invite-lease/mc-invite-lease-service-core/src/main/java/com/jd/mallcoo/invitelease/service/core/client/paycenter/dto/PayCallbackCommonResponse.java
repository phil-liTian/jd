package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class PayCallbackCommonResponse {
    /**
     * 通知返回内容
     */
    private String notifyBackContent;

    /**
     * 通知返回类型
     */
    private int notifyBackType;

    /**
     * HTTP状态码
     */
    private int httpStatusCode;


    public String getNotifyBackContent() {
        return notifyBackContent;
    }

    public void setNotifyBackContent(String notifyBackContent) {
        this.notifyBackContent = notifyBackContent;
    }

    public int getNotifyBackType() {
        return notifyBackType;
    }

    public void setNotifyBackType(int notifyBackType) {
        this.notifyBackType = notifyBackType;
    }

    public int getHttpStatusCode() {
        return httpStatusCode;
    }

    public void setHttpStatusCode(int httpStatusCode) {
        this.httpStatusCode = httpStatusCode;
    }
}
