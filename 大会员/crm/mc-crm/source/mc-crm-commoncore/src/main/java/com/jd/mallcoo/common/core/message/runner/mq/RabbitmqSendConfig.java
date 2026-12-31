package com.jd.mallcoo.common.core.message.runner.mq;

/**
 * Rabbitmq 发送时配置
 *
 * @author yuanchengman
 * @date 2021-07-29
 */
class RabbitmqSendConfig {

    private String exchangeName;

    private String routingKey;

    public RabbitmqSendConfig(String exchangeName, String routingKey) {
        this.exchangeName = exchangeName;
        this.routingKey = routingKey;
    }

    public String getExchangeName() {
        return exchangeName;
    }

    public void setExchangeName(String exchangeName) {
        this.exchangeName = exchangeName;
    }

    public String getRoutingKey() {
        return routingKey;
    }

    public void setRoutingKey(String routingKey) {
        this.routingKey = routingKey;
    }
}
