package com.jd.mallcoo.common.apidto.hangfire.request;

import cn.hutool.core.lang.UUID;
import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.common.apidto.Header;
import com.jd.mallcoo.common.apidto.RequestModel;

/**
 * @author yuanchengman
 * @date 2022-05-31
 */
public class JobRequest<T>  extends RequestModel {
    private static final String DEFAULT_QUEUE = "default";

    @JsonProperty("appID")
    private String appId;

    private String routeUrl;

    private String[] appTags;

    private String queue;

    @JsonProperty("mallID")
    private long mallId;

    private String suffix;

    private T data;

    private String source;

    public JobRequest() {
        this(StrUtil.EMPTY, StrUtil.EMPTY, null, StrUtil.EMPTY, StrUtil.EMPTY, null);
    }

    public JobRequest(String appId, String routeUrl, String[] appTags, String queue, String suffix, T data) {
        this(appId, routeUrl, appTags, queue, 0L, suffix, data);
    }

    public JobRequest(String appId, String routeUrl, String[] appTags, String queue, long mallId, String suffix, T data) {
        this.appId = appId;
        this.routeUrl = routeUrl;
        this.appTags = appTags;
        this.queue = StrUtil.isBlank(queue) ? DEFAULT_QUEUE : queue;
        this.mallId = mallId;
        this.suffix = suffix;
        this.data = data;
        Header header = new Header();
        header.setTraceId(UUID.randomUUID().toString(true));
        this.header = header;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getRouteUrl() {
        return routeUrl;
    }

    public void setRouteUrl(String routeUrl) {
        this.routeUrl = routeUrl;
    }

    public String[] getAppTags() {
        return appTags;
    }

    public void setAppTags(String[] appTags) {
        this.appTags = appTags;
    }

    public String getQueue() {
        return queue;
    }

    public void setQueue(String queue) {
        this.queue = queue;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getSuffix() {
        return suffix;
    }

    public void setSuffix(String suffix) {
        this.suffix = suffix;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }
}
