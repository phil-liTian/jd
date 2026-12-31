package com.jd.mallcoo.track.common.kafka;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

/**
 * 埋点 Topic 配置类，从配置文件中读取 Kafka 主题名称。
 * <p>包含页面访问、用户访问、事件埋点、第三方埋点等主题配置。</p>
 */
@Component
@ConfigurationProperties(prefix = "spring.kafka.topic.track")
public class TrackTopicConfig {

    /**
     * 访问页面埋点日志主题
     */
    private String page;

    /**
     * 用户页面访问埋点日志主题
     */
    private String visit;

    /**
     * 动作埋点日志主题
     */
    private String event;

    /**
     * 第三方埋点日志主题
     */
    private String thirdParty;

    /**
     * 第三方埋点日志（原始数据）主题
     */
    private String thirdPartyOrigin;

    public String getPage() {
        return page;
    }

    public void setPage(String page) {
        this.page = page;
    }

    public String getVisit() {
        return visit;
    }

    public void setVisit(String visit) {
        this.visit = visit;
    }

    public String getEvent() {
        return event;
    }

    public void setEvent(String event) {
        this.event = event;
    }

    public String getThirdParty() {
        return thirdParty;
    }

    public void setThirdParty(String thirdParty) {
        this.thirdParty = thirdParty;
    }

    public String getThirdPartyOrigin() {
        return thirdPartyOrigin;
    }

    public void setThirdPartyOrigin(String thirdPartyOrigin) {
        this.thirdPartyOrigin = thirdPartyOrigin;
    }
}
