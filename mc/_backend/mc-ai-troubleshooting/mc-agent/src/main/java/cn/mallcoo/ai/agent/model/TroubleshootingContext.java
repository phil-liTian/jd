package cn.mallcoo.ai.agent.model;

import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import lombok.extern.slf4j.Slf4j;
import reactor.core.publisher.Sinks;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.concurrent.atomic.AtomicInteger;

/**
 * Per-call 排障上下文，存储在 RuntimeContext 中（通过 RuntimeContext.put(TroubleshootingContext.class, ...)）。
 *
 * 遵循 AgentScope 文档要求：请求级状态不得存在 Middleware/Tool 实例字段，
 * 必须通过 RuntimeContext 传递，各层通过 ctx.get(TroubleshootingContext.class) 获取。
 *
 * 包含：
 *   - 会话路由字段（taskId / sessionId / channelId / requestId / mallId / mpSession）
 *   - 事件 Sink（推送 SSE 事件给前端）
 *   - 轮次计数器（ReAct Loop 的第几轮推理）
 *   - 最近工具调用 key 列表（用于 stall 检测）
 *   - 成功数据源计数（用于计算 confidence）
 */
@Slf4j
public class TroubleshootingContext {

    private final String taskId;
    private final String sessionId;
    private final String channelId;
    private final String requestId;
    private final Long mallId;
    private final String mpSession;
    private final String operatorId;
    private final String operatorName;
    private final List<String> businessTags;
    private final Sinks.Many<TroubleshootingEvent> sink;

    private final AtomicInteger roundCounter = new AtomicInteger(0);
    private final List<String> recentToolCallKeys = Collections.synchronizedList(new ArrayList<>());
    private final AtomicInteger successfulDataSourceCount = new AtomicInteger(0);
    /** 最近一次多数据源交叉验证结果（供 persistAndEmitConclusion 调整 confidence） */
    private volatile CrossVerifyResult crossVerifyResult;

    public TroubleshootingContext(String taskId, String sessionId, String channelId,
                                   String requestId, Long mallId, String mpSession,
                                   String operatorId, String operatorName,
                                   List<String> businessTags,
                                   Sinks.Many<TroubleshootingEvent> sink) {
        this.taskId        = taskId;
        this.sessionId     = sessionId;
        this.channelId     = channelId;
        this.requestId     = requestId;
        this.mallId        = mallId;
        this.mpSession     = mpSession;
        this.operatorId    = operatorId;
        this.operatorName  = operatorName;
        this.businessTags  = businessTags != null ? businessTags : List.of();
        this.sink          = sink;
    }

    public String getTaskId()            { return taskId; }
    public String getSessionId()         { return sessionId; }
    public String getChannelId()         { return channelId; }
    public String getRequestId()         { return requestId; }
    public Long getMallId()            { return mallId; }
    public String getMpSession()         { return mpSession; }
    public String getOperatorId()        { return operatorId; }
    public String getOperatorName()      { return operatorName; }
    public List<String> getBusinessTags(){ return businessTags; }
    public Sinks.Many<TroubleshootingEvent> getSink() { return sink; }

    public int incrementRound()   { return roundCounter.incrementAndGet(); }
    public int getRound()         { return roundCounter.get(); }

    public List<String> getRecentToolCallKeys() { return recentToolCallKeys; }

    public void incrementSuccessfulDataSourceCount() { successfulDataSourceCount.incrementAndGet(); }
    public int getSuccessfulDataSourceCount()        { return successfulDataSourceCount.get(); }

    public CrossVerifyResult getCrossVerifyResult()       { return crossVerifyResult; }
    public void setCrossVerifyResult(CrossVerifyResult r) { this.crossVerifyResult = r; }

    /** 安全推送事件（实例版，委托静态版） */
    public void emitSafe(TroubleshootingEvent event) {
        emitSafe(sink, event);
    }

    /**
     * 安全推送事件：检查 tryEmitNext 返回值，对并发 emit（FAIL_NON_SERIALIZED）自旋重试，
     * 缓冲满（FAIL_OVERFLOW）记 warn，无订阅者/已终止按语义丢弃。
     * 注意：tryEmitNext 不抛异常、返回 EmitResult，不能用 try-catch 忽略返回值，
     * 否则事件静默丢失（流式内容偶发消失的根因即此误用）。
     */
    public static void emitSafe(Sinks.Many<TroubleshootingEvent> sink, TroubleshootingEvent event) {
        if (sink == null || event == null) return;
        for (int i = 0; i < 8; i++) {
            Sinks.EmitResult r = sink.tryEmitNext(event);
            if (r.isSuccess()) return;
            // 多线程并发 emit：让出时间片后重试，避免事件丢失
            if (r == Sinks.EmitResult.FAIL_NON_SERIALIZED) {
                Thread.yield();
                continue;
            }
            if (r == Sinks.EmitResult.FAIL_OVERFLOW) {
                log.warn("SSE sink overflow, event dropped: {}", event.getType());
            }
            // FAIL_ZERO_SUBSCRIBER（前端断连）/ FAIL_TERMINATED（sink 已关闭）：无意义重试，丢弃
            return;
        }
        log.warn("SSE emit failed after retries (NON_SERIALIZED): {}", event.getType());
    }
}
