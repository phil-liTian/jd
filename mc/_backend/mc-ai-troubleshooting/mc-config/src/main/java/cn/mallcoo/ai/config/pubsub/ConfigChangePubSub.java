package cn.mallcoo.ai.config.pubsub;

import cn.mallcoo.ai.storage.redis.ConfigCacheService;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.data.redis.listener.ChannelTopic;
import org.springframework.data.redis.listener.RedisMessageListenerContainer;
import org.springframework.data.redis.listener.adapter.MessageListenerAdapter;
import org.springframework.stereotype.Component;

import jakarta.annotation.PostConstruct;

/**
 * 业务配置变更广播：基于 Redis Pub/Sub。
 * 某节点写入新配置后广播到所有节点，各节点收到后清除本地 Redis 缓存，
 * 保证多副本部署时配置一致性。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class ConfigChangePubSub {

    static final String CHANNEL = "mc:config:change";

    private final StringRedisTemplate redisTemplate;
    private final RedisMessageListenerContainer listenerContainer;
    private final ConfigCacheService cacheService;

    @PostConstruct
    public void subscribe() {
        MessageListenerAdapter adapter = new MessageListenerAdapter(this, "onMessage");
        // Spring Data Redis 3.x 需要显式调用 afterPropertiesSet() 初始化内部 invoker，
        // 否则并发收到消息时 invoker 为 null 导致 NPE
        adapter.afterPropertiesSet();
        listenerContainer.addMessageListener(adapter, new ChannelTopic(CHANNEL));
        log.info("Subscribed to config change channel: {}", CHANNEL);
    }

    public void publishChange(String businessCode, int newVersion) {
        String message = businessCode + ":" + newVersion;
        redisTemplate.convertAndSend(CHANNEL, message);
        log.info("Published config change: {}", message);
    }

    /** Redis Pub/Sub 消息回调 */
    public void onMessage(String message) {
        try {
            String[] parts = message.split(":", 2);
            String businessCode = parts[0];
            log.info("Received config change for businessCode={}", businessCode);
            cacheService.evict(businessCode);
        } catch (Exception e) {
            log.warn("Error handling config change message: {}", message, e);
        }
    }
}
