package com.jd.mallcoo.common.core.message;

import cn.hutool.core.map.MapUtil;
import cn.hutool.core.util.StrUtil;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

import java.util.HashMap;
import java.util.Map;


/**
 * 事件配置，读取配置文件和默认配置中的值，并以配置文件中的值优化。
 * <p>
 * application.properties配置示例<br/>
 * 全局重试次数: message.global-retry-count:3<br/>
 * 事件调用接口的host: message.api-host:http://openapi10-t.mallcoo.cn<br/>
 * 事件调用接口的url: message.api-url.[MessageTypeEnum]=/user/register<br/>
 * 事件接口单独重试次数: message.api-retry-count.[MessageTypeEnum]=2<br/>
 * 事件发送到RabbitMq的ExchangeName: message.rabbit-mq-exchange-name.[MessageTypeEnum]=exchangeName1<br/>
 * 事件发送到RabbitMq的RoutingKey: message.rabbit-mq-routing-key.[MessageTypeEnum]=routingKey1<br/>
 * </p>
 *
 * @author yuanchengman
 * @date 2021-07-26
 */
@Configuration
@ConfigurationProperties(prefix = "message")
public class MessageConfig {
    public MessageConfig() {
        this.globalRetryCount = DefaultMessageConfig.GLOBAL_RETRY_COUNT;
        this.apiUrl = DefaultMessageConfig.DEFAULT_API_URL_MAP;
        this.apiRetryCount = new HashMap<>();
        this.rabbitMqExchangeName = DefaultMessageConfig.DEFAULT_EXCHANGE_NAME_MAP;
        this.rabbitMqRoutingKey = DefaultMessageConfig.DEFAULT_ROUTING_KEY_MAP;
    }

    /**
     * 事件调用接口时的全局重试次数，不配置则使用 GLOBAL_RETRY_COUNT
     */
    private Integer globalRetryCount;

    /**
     * 事件调用接口时的接口域名
     */
    private String apiHost;

    /**
     * 事件接口地址配置，可以配置全地址，如http://xxx.com/api/user/get，优先使用全地址；
     * 也可以只配置相对地址，相对地址会默认拼接上 apiHost。
     */
    private Map<Integer, String> apiUrl;

    /**
     * 事件接口重试次数，不配置则使用 globalRetryCount 的值
     */
    private Map<Integer, Integer> apiRetryCount;

    /**
     * 事件发送到RabbitMq时需要的ExchangeName
     */
    private Map<Integer, String> rabbitMqExchangeName;

    /**
     * 事件发送到RabbitMq时需要的RoutingKey
     */
    private Map<Integer, String> rabbitMqRoutingKey;

    public Integer getGlobalRetryCount() {
        return globalRetryCount;
    }

    public void setGlobalRetryCount(Integer globalRetryCount) {
        this.globalRetryCount = globalRetryCount == null ? DefaultMessageConfig.GLOBAL_RETRY_COUNT : globalRetryCount;
    }

    public String getApiHost() {
        return apiHost;
    }

    public void setApiHost(String apiHost) {
        if (StrUtil.isBlank(apiHost)) {
            throw new RuntimeException("message.api-host cannot be null");
        }
        this.apiHost = apiHost;
    }

    public Map<Integer, String> getApiUrl() {
        return apiUrl;
    }

    public String getApiUrl(Integer messageType) {
        String url = apiUrl.get(messageType);
        if (StrUtil.isBlank(url)) {
            throw new RuntimeException("api url can not be empty");
        }

        if (StrUtil.startWith(url, "http", true)) {
            return url;
        }

        String prefixUrl = StrUtil.removeSuffix(this.apiHost, "/");
        String suffUrl = StrUtil.prependIfMissing(url, "/");
        return prefixUrl + suffUrl;
    }

    public void setApiUrl(Map<Integer, String> apiUrl) {
        if (MapUtil.isEmpty(apiUrl)) {
            return;
        }

        apiUrl.forEach((key, value) -> {
            if (!StrUtil.isBlank(value)) {
                this.apiUrl.put(key, DefaultMessageConfig.DEFAULT_API_URL_MAP.get(key));
            }
        });
    }

    public Map<Integer, Integer> getApiRetryCount() {
        return apiRetryCount;
    }

    public Integer getApiRetryCount(Integer messageType) {
        return MapUtil.isEmpty(apiRetryCount) || apiRetryCount.get(messageType) == null
                ? this.getGlobalRetryCount()
                : apiRetryCount.get(messageType);
    }

    public void setApiRetryCount(Map<Integer, Integer> apiRetryCount) {
        this.apiRetryCount = apiRetryCount;
    }

    public Map<Integer, String> getRabbitMqExchangeName() {
        return rabbitMqExchangeName;
    }

    public void setRabbitMqExchangeName(Map<Integer, String> rabbitMqExchangeName) {
        if (MapUtil.isEmpty(rabbitMqExchangeName)) {
            return;
        }

        rabbitMqExchangeName.forEach((key, value) -> {
            if (!StrUtil.isBlank(value)) {
                this.rabbitMqExchangeName.put(key, DefaultMessageConfig.DEFAULT_EXCHANGE_NAME_MAP.get(key));
            }
        });
    }

    public Map<Integer, String> getRabbitMqRoutingKey() {
        return rabbitMqRoutingKey;
    }

    public void setRabbitMqRoutingKey(Map<Integer, String> rabbitMqRoutingKey) {
        if (MapUtil.isEmpty(rabbitMqRoutingKey)) {
            return;
        }

        rabbitMqRoutingKey.forEach((key, value) -> {
            if (!StrUtil.isBlank(value)) {
                this.rabbitMqRoutingKey.put(key, DefaultMessageConfig.DEFAULT_ROUTING_KEY_MAP.get(key));
            }
        });
    }
}
