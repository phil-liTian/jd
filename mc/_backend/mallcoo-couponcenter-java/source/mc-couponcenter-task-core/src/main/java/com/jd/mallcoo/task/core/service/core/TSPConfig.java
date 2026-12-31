package com.jd.mallcoo.task.core.service.core;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

/**
 * 任务调度配置（Hangfire）
 */
@Component
@ConfigurationProperties(prefix = "tspconfig")
public class TSPConfig {
    
    //region 发券后的券信息同步调度任务
    
    /**
     * 应用ID
     */
    private String sendCouponSyncAppID;
    
    /**
     * hangfire回调url
     */
    private String sendCouponSyncRouteUrl;
    
    //endregion
    
    //region 异步发券任务
    
    /**
     * 应用ID
     */
    private String sendCouponLineAppID;
    
    /**
     * hangfire回调url
     */
    private String sendCouponLineRouteUrl;
    
    //endregion
    
    //region 异步发券结果通知任务
    
    /**
     * 应用ID
     */
    private String sendCouponResultInformAppID;
    
    /**
     * hangfire回调url
     */
    private String sendCouponResultInformRouteUrl;
    
    //endregion
    
    // Getter和Setter方法
    
    public String getSendCouponSyncAppID() {
        return sendCouponSyncAppID;
    }
    
    public void setSendCouponSyncAppID(String sendCouponSyncAppID) {
        this.sendCouponSyncAppID = sendCouponSyncAppID;
    }
    
    public String getSendCouponSyncRouteUrl() {
        return sendCouponSyncRouteUrl;
    }
    
    public void setSendCouponSyncRouteUrl(String sendCouponSyncRouteUrl) {
        this.sendCouponSyncRouteUrl = sendCouponSyncRouteUrl;
    }
    
    public String getSendCouponLineAppID() {
        return sendCouponLineAppID;
    }
    
    public void setSendCouponLineAppID(String sendCouponLineAppID) {
        this.sendCouponLineAppID = sendCouponLineAppID;
    }
    
    public String getSendCouponLineRouteUrl() {
        return sendCouponLineRouteUrl;
    }
    
    public void setSendCouponLineRouteUrl(String sendCouponLineRouteUrl) {
        this.sendCouponLineRouteUrl = sendCouponLineRouteUrl;
    }
    
    public String getSendCouponResultInformAppID() {
        return sendCouponResultInformAppID;
    }
    
    public void setSendCouponResultInformAppID(String sendCouponResultInformAppID) {
        this.sendCouponResultInformAppID = sendCouponResultInformAppID;
    }
    
    public String getSendCouponResultInformRouteUrl() {
        return sendCouponResultInformRouteUrl;
    }
    
    public void setSendCouponResultInformRouteUrl(String sendCouponResultInformRouteUrl) {
        this.sendCouponResultInformRouteUrl = sendCouponResultInformRouteUrl;
    }
}