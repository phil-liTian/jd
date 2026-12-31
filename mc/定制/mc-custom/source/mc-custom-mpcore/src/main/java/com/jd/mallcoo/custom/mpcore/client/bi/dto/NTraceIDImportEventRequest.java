package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.HashMap;

public class NTraceIDImportEventRequest {

    @JsonProperty("MallId")
    private Long mallId;
    @JsonProperty("EventType")
    private Long eventType;
    @JsonProperty("AppId")
    private String appId;
    @JsonProperty("Body")
    private String body;
    @JsonIgnore
    private HashMap<String,Object> data;

    public HashMap<String, Object> getData() {
        return data;
    }

    public void setData(HashMap<String, Object> data) {
        this.data = data;
        body= JSON.toJSONString(data);
    }

    public String getBody() {
        return body;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getEventType() {
        return eventType;
    }

    public void setEventType(Long eventType) {
        this.eventType = eventType;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }


    public void setBody(String body) {
        this.body = body;
    }
}
