package com.jd.mallcoo.cardvoucher.client.hangfire.request;


import com.jd.mallcoo.cardvoucher.client.hangfire.entity.BatchEnqueueInfoIn;

import java.util.List;

/**
 * @author gelian
 * @date 2022/7/12
 */
public class BatchStagingRequest {
    private String traceId;

    private String appId;

    private String routeUrl;

    private List<BatchEnqueueInfoIn> data;

    private boolean isDelay;

    public String getTraceId() {
        return this.traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
    }

    public String getAppId() {
        return this.appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getRouteUrl() {
        return this.routeUrl;
    }

    public void setRouteUrl(String routeUrl) {
        this.routeUrl = routeUrl;
    }

    public List<BatchEnqueueInfoIn> getData() {
        return this.data;
    }

    public void setData(List<BatchEnqueueInfoIn> data) {
        this.data = data;
    }

    public boolean getIsDelay() {
        return this.isDelay;
    }

    public void setIsDelay(boolean delay) {
        this.isDelay = delay;
    }
}
