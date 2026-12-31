package com.jd.mallcoo.crm.domain;

public class CallOpenApiConfigEntity {
    private String url;

    private int callTimes;

    public CallOpenApiConfigEntity(String url, int callTimes) {
        this.url = url;
        this.callTimes = callTimes;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public int getCallTimes() {
        return callTimes;
    }

    public void setCallTimes(int callTimes) {
        this.callTimes = callTimes;
    }
}
