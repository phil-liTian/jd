package com.jd.mallcoo.cardvoucher.client.hangfire.request;

import java.net.InetAddress;
import java.net.UnknownHostException;
import java.time.LocalDateTime;
import java.time.ZoneOffset;

/**
 * @author yuanchengman
 * @date 2022-05-30
 */
public class StagingRequest<T> {
    private StagingRequestHeader header;

    private String traceId;

    private String appId;

    private String routeUrl;

    private long mallId;

    private String suffix;

    private T data;

    protected void initHeader() {
        header = new StagingRequestHeader();
        try {
            header.setClient(InetAddress.getLocalHost().getHostName());
        } catch (UnknownHostException ignored) {
        }
        header.setTime(LocalDateTime.now(ZoneOffset.UTC).atZone(ZoneOffset.UTC).toEpochSecond());
        header.setVersion("3.3.0");
    }

    public StagingRequestHeader getHeader() {
        return header;
    }

    public void setHeader(StagingRequestHeader header) {
        this.header = header;
    }

    public String getTraceId() {
        return traceId;
    }

    public void setTraceId(String traceId) {
        this.traceId = traceId;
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
}
