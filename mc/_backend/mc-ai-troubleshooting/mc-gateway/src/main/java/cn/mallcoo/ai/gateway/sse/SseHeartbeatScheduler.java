package cn.mallcoo.ai.gateway.sse;

import jakarta.annotation.PreDestroy;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.mvc.method.annotation.SseEmitter;

import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;

/**
 * SSE 心跳调度器：周期性向 SseEmitter 发送注释帧（:hb），刷新 nginx/LB 的读超时。
 *
 * <p>背景：生产 LB 默认读超时 60s，而 SSE 在 CONCLUSION→IDLE 后等待用户追问期间无事件
 * 流出，连接会被网关判定超时返回 504，导致随后 /answer 触发的新一轮 startLoop 事件丢失。
 * 注释帧不触发前端 EventSource 的 onmessage，但会刷新连接活跃性，避免中间层切断。
 *
 * <p>停止策略：emitter 关闭后下一次心跳 send 会抛异常，scheduleAtFixedRate 捕获到未处理
 * 异常会自动取消该任务，无需调用方显式清理（回调里仍会 cancel 一次兜底，避免关闭窗口期
 * 的最后一次无效发送）。
 */
@Slf4j
@Component
public class SseHeartbeatScheduler {

    /** 心跳间隔（秒），必须小于 LB/nginx 的读超时（默认 60s），留足余量 */
    private final long intervalSec;

    // 心跳任务极轻量，2 个 daemon 线程足以支撑并发排障会话；daemon 避免阻止 JVM 退出
    private final ScheduledExecutorService scheduler = Executors.newScheduledThreadPool(2, r -> {
        Thread t = new Thread(r, "sse-heartbeat");
        t.setDaemon(true);
        return t;
    });

    public SseHeartbeatScheduler(
            @Value("${mallcoo.sse.heartbeat-interval-sec:20}") long intervalSec) {
        this.intervalSec = intervalSec;
    }

    /**
     * 启动周期心跳。emitter 关闭后 send 抛异常，任务自动取消停止后续重试。
     *
     * @return 心跳任务句柄，供调用方在 emitter 结束时 cancel 兜底
     */
    public ScheduledFuture<?> start(SseEmitter emitter) {
        return scheduler.scheduleAtFixedRate(() -> {
            try {
                emitter.send(SseEmitter.event().comment("hb"));
            } catch (Exception e) {
                // emitter 已关闭（客户端断开 / complete / timeout）：停止自身，不再发往死连接
                log.debug("SSE heartbeat stopped for closed emitter: {}", e.getMessage());
                throw new RuntimeException(e);
            }
        }, intervalSec, intervalSec, TimeUnit.SECONDS);
    }

    /** 停止心跳（emitter 结束回调里调用兜底） */
    public void stop(ScheduledFuture<?> future) {
        if (future != null) {
            future.cancel(false);
        }
    }

    @PreDestroy
    public void shutdown() {
        scheduler.shutdownNow();
    }
}
