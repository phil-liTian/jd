package com.jd.mallcoo.common.component;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

/**
 * @author gelian
 * @date 2026/2/27
 *
 */
@Component
@ConfigurationProperties(prefix = "rabbitmq")
public class MqClientConfig {

    /**
     * 券核销消息队列RouteKey
     */
    private String rabbitMqUseStateRouteKey;

    /**
     * 券核销消息队列Exchange
     */
    private String rabbitMqUseStateExchange;

    /**
     * 券状态变更队列Queue
     */
    private String rabbitMqUploadCardVoucherUseStateQueue;

    /**
     * 券中心通用Exchange
     */
    private String rabbitMqExchange;

    /**
     * 商户与业务对应关系队列RouteKey
     */
    private String rabbitMqShopRelationRouteKey;

    /**
     * 渠道券模板变更发送通知事件RouteKey
     */
    private String ruleChangeNotifyRouteKey;

    public String getRabbitMqUseStateRouteKey() {
        return this.rabbitMqUseStateRouteKey;
    }

    public void setRabbitMqUseStateRouteKey(String rabbitMqUseStateRouteKey) {
        this.rabbitMqUseStateRouteKey = rabbitMqUseStateRouteKey;
    }

    public String getRabbitMqUseStateExchange() {
        return this.rabbitMqUseStateExchange;
    }

    public void setRabbitMqUseStateExchange(String rabbitMqUseStateExchange) {
        this.rabbitMqUseStateExchange = rabbitMqUseStateExchange;
    }

    public String getRabbitMqUploadCardVoucherUseStateQueue() {
        return this.rabbitMqUploadCardVoucherUseStateQueue;
    }

    public void setRabbitMqUploadCardVoucherUseStateQueue(String rabbitMqUploadCardVoucherUseStateQueue) {
        this.rabbitMqUploadCardVoucherUseStateQueue = rabbitMqUploadCardVoucherUseStateQueue;
    }

    public String getRabbitMqExchange() {
        return this.rabbitMqExchange;
    }

    public void setRabbitMqExchange(String rabbitMqExchange) {
        this.rabbitMqExchange = rabbitMqExchange;
    }

    public String getRabbitMqShopRelationRouteKey() {
        return this.rabbitMqShopRelationRouteKey;
    }

    public void setRabbitMqShopRelationRouteKey(String rabbitMqShopRelationRouteKey) {
        this.rabbitMqShopRelationRouteKey = rabbitMqShopRelationRouteKey;
    }

    public String getRuleChangeNotifyRouteKey() {
        return this.ruleChangeNotifyRouteKey;
    }

    public void setRuleChangeNotifyRouteKey(String ruleChangeNotifyRouteKey) {
        this.ruleChangeNotifyRouteKey = ruleChangeNotifyRouteKey;
    }
}