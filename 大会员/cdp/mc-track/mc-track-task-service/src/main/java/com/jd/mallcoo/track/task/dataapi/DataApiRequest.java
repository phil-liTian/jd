package com.jd.mallcoo.track.task.dataapi;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 数据接入请求参数类，封装数据接入服务的请求参数。
 */
public class DataApiRequest {

    /**
     * 请求体 JSON 字符串
     */
    @JsonProperty("Body")
    private String body;

    /**
     * 开发者 ID
     */
    @JsonProperty("AppId")
    private String appId;

    /**
     * 项目 ID
     */
    @JsonProperty("MallId")
    private Long mallId;

    /**
     * 事件类型
     */
    @JsonProperty("EventType")
    private Long eventType;

    public String getBody() {
        return body;
    }

    public void setBody(String body) {
        this.body = body;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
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
}
