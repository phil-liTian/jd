package com.jd.mallcoo.tuan.common.task;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 任务信息
 */
public class TaskInfo {

    /**
     * 关键字
     */
    @JsonProperty("Key")
    private String key;

    /**
     * 标识
     */
    @JsonProperty("Id")
    private String id;

    /**
     * 上下文
     */
    @JsonProperty("Context")
    private Map<String, Object> context;

    /**
     * 延迟时间毫秒数(降低task执行频率)
     */
    @JsonProperty("DelayMills")
    private int delayMills;

    /**
     * 自定义执行时间
     */
    @JsonProperty("CustomRunTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime customRunTime;

    /**
     * 是否需要Guid
     */
    @JsonProperty("IsNeedGuid")
    private boolean isNeedGuid;

    /**
     * 是否发布Exchange
     */
    @JsonProperty("IsUseExchange")
    private boolean isUseExchange;

    @JsonProperty("RouteKey")
    private String routeKey;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Map<String, Object> getContext() {
        return context;
    }

    public void setContext(Map<String, Object> context) {
        this.context = context;
    }

    public int getDelayMills() {
        return delayMills;
    }

    public void setDelayMills(int delayMills) {
        this.delayMills = delayMills;
    }

    public LocalDateTime getCustomRunTime() {
        return customRunTime;
    }

    public void setCustomRunTime(LocalDateTime customRunTime) {
        this.customRunTime = customRunTime;
    }

    public boolean getIsNeedGuid() {
        return isNeedGuid;
    }

    public void setIsNeedGuid(boolean isNeedGuid) {
        this.isNeedGuid = isNeedGuid;
    }

    public boolean getIsUseExchange() {
        return isUseExchange;
    }

    public void setIsUseExchange(boolean isUseExchange) {
        this.isUseExchange = isUseExchange;
    }

    public String getRouteKey() {
        return routeKey;
    }

    public void setRouteKey(String routeKey) {
        this.routeKey = routeKey;
    }
}