package com.jd.mallcoo.custom.core.client.custom.dto;

public class TryUpdateReportRequest {
    private long mallId;
    private String date;
    private boolean isSkipAttribute;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public boolean isSkipAttribute() {
        return isSkipAttribute;
    }

    public void setSkipAttribute(boolean skipAttribute) {
        isSkipAttribute = skipAttribute;
    }
}