package cn.mallcoo.ai.agent.hook;

import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import cn.mallcoo.ai.agent.model.TroubleshootingContext;
import io.agentscope.core.agent.Agent;
import io.agentscope.core.agent.RuntimeContext;
import io.agentscope.core.event.*;
import io.agentscope.core.middleware.ActingInput;
import io.agentscope.core.middleware.AgentInput;
import io.agentscope.core.middleware.MiddlewareBase;
import io.agentscope.core.middleware.ReasoningInput;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;
import reactor.core.publisher.Flux;

import java.util.List;
import java.util.function.Function;

/**
 * AgentScope 2.x MiddlewareBase 实现。
 * 将 ReActAgent 的推理/行动事件桥接到 TroubleshootingEvent Flux，供 SSE 推送给前端。
 *
 * 遵循 AgentScope 文档：per-call 状态从 RuntimeContext.get(TroubleshootingContext.class) 获取，
 * 不在 middleware 实例字段上存储请求级状态。
 *
 * 事件映射：
 *   onReasoning → TextBlockDeltaEvent 拼接 thought，TextBlockEndEvent 推送 THOUGHT + LOOP_ROUND
 *   onActing    → ToolCallStartEvent 推送 SUB_AGENT_START，ToolResultEndEvent 推送 OBSERVATION
 *   onAgent     → 顶层错误捕获推送 ERROR
 */
@Slf4j
@Component
public class TroubleshootingHook implements MiddlewareBase {

    private static final int STALL_WINDOW = 2;

    // -----------------------------------------------------------------------
    // onReasoning: 收集 THOUGHT 文本，轮次计数
    // -----------------------------------------------------------------------

    @Override
    public Flux<AgentEvent> onReasoning(
            Agent agent,
            RuntimeContext ctx,
            ReasoningInput input,
            Function<ReasoningInput, Flux<AgentEvent>> next) {

        TroubleshootingContext tc = ctx.get(TroubleshootingContext.class);
        if (tc == null) return next.apply(input);

        int round = tc.incrementRound();
        tc.emitSafe(TroubleshootingEvent.loopRound(round));

        StringBuilder thoughtBuf = new StringBuilder();

        return next.apply(input)
                .doOnNext(event -> {
                    if (event instanceof TextBlockDeltaEvent delta) {
                        String d = delta.getDelta();
                        thoughtBuf.append(d);
                        tc.emitSafe(TroubleshootingEvent.textDelta(d));
                    } else if (event instanceof TextBlockEndEvent) {
                        String thought = thoughtBuf.toString().trim();
                        if (!thought.isBlank()) {
                            tc.emitSafe(TroubleshootingEvent.thoughtText(thought));
                        }
                        thoughtBuf.setLength(0);
                    }
                })
                .doOnError(e -> tc.emitSafe(TroubleshootingEvent.error(e.getMessage())));
    }

    // -----------------------------------------------------------------------
    // onActing: 工具调用前推送 SUB_AGENT_START，结束后推送 OBSERVATION
    // -----------------------------------------------------------------------

    @Override
    public Flux<AgentEvent> onActing(
            Agent agent,
            RuntimeContext ctx,
            ActingInput input,
            Function<ActingInput, Flux<AgentEvent>> next) {

        TroubleshootingContext tc = ctx.get(TroubleshootingContext.class);
        if (tc == null) return next.apply(input);

        java.util.Map<String, StringBuilder> resultBufs = new java.util.concurrent.ConcurrentHashMap<>();

        return next.apply(input)
                .doOnNext(event -> {
                    if (event instanceof ToolCallStartEvent start) {
                        String toolName = start.getToolCallName();
                        String callKey  = toolName + ":" + start.getToolCallId();
                        List<String> recentKeys = tc.getRecentToolCallKeys();
                        recentKeys.add(callKey);

                        if (recentKeys.size() >= STALL_WINDOW) {
                            List<String> recent = recentKeys.subList(
                                    recentKeys.size() - STALL_WINDOW, recentKeys.size());
                            String firstTool = recent.get(0).split(":")[0];
                            if (recent.stream().allMatch(k -> k.startsWith(firstTool + ":"))) {
                                log.warn("[StallDetection] Same tool repeated {}x: {}", STALL_WINDOW, toolName);
                                tc.emitSafe(TroubleshootingEvent.stalled());
                            }
                        }
                        tc.emitSafe(TroubleshootingEvent.subAgentStart(toolName, ""));
                        resultBufs.put(start.getToolCallId(), new StringBuilder());

                    } else if (event instanceof ToolResultTextDeltaEvent delta) {
                        StringBuilder buf = resultBufs.get(delta.getToolCallId());
                        if (buf != null) buf.append(delta.getDelta());

                    } else if (event instanceof ToolResultEndEvent end) {
                        String toolName = end.getToolCallName();
                        StringBuilder buf = resultBufs.remove(end.getToolCallId());
                        String summary = buf != null ? buf.toString() : end.getState().getValue();
                        if (summary.length() > 800) summary = summary.substring(0, 800) + "...";
                        tc.emitSafe(TroubleshootingEvent.observationText(toolName, summary));
                    }
                })
                .doOnError(e -> tc.emitSafe(TroubleshootingEvent.error(e.getMessage())));
    }

    // -----------------------------------------------------------------------
    // onAgent: 顶层错误捕获
    // -----------------------------------------------------------------------

    @Override
    public Flux<AgentEvent> onAgent(
            Agent agent,
            RuntimeContext ctx,
            AgentInput input,
            Function<AgentInput, Flux<AgentEvent>> next) {

        TroubleshootingContext tc = ctx.get(TroubleshootingContext.class);
        return next.apply(input)
                .doOnError(e -> {
                    if (tc != null) tc.emitSafe(TroubleshootingEvent.error(e.getMessage()));
                });
    }
}
