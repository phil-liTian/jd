package cn.mallcoo.ai.agent.session;

import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import org.springframework.stereotype.Component;
import reactor.core.publisher.Sinks;

import java.util.Map;
import java.util.Optional;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 内存管理 taskId → Sinks.Many 的生命周期。
 * Sinks.Many 不可序列化到 Redis，必须在单节点内存中持有。
 * SSE 连接断开或会话结束时调用 release() 清理。
 */
@Component
public class SinkManager {

    private final Map<String, Sinks.Many<TroubleshootingEvent>> sinks = new ConcurrentHashMap<>();

    public Sinks.Many<TroubleshootingEvent> create(String taskId) {
        // 缓冲 1024：吸收前端慢/瞬时断连期间的流式事件，降低 FAIL_OVERFLOW 丢弃概率
        Sinks.Many<TroubleshootingEvent> sink = Sinks.many().multicast().onBackpressureBuffer(1024, false);
        sinks.put(taskId, sink);
        return sink;
    }

    /** 存在则返回已有 sink，不存在则新建。用于 SSE 重连或 /answer 断连恢复场景。 */
    public Sinks.Many<TroubleshootingEvent> getOrCreate(String taskId) {
        return sinks.computeIfAbsent(taskId,
                k -> Sinks.many().multicast().onBackpressureBuffer(1024, false));
    }

    public Optional<Sinks.Many<TroubleshootingEvent>> get(String taskId) {
        return Optional.ofNullable(sinks.get(taskId));
    }

    public void release(String taskId) {
        sinks.remove(taskId);
    }

    public boolean exists(String taskId) {
        return sinks.containsKey(taskId);
    }
}
