package cn.mallcoo.ai.agent.master;

import cn.mallcoo.ai.storage.document.FaultCategory;
import lombok.Builder;
import lombok.Data;

import java.util.Map;

/** 排障 Loop 流式事件，推送给 WebSocket/SSE 客户端 */
@Data
@Builder
public class TroubleshootingEvent {

    public enum Type {
        LOOP_ROUND,           // 新一轮开始
        MEMORY_LOAD,          // 加载记忆
        TEXT_DELTA,           // 结论流式 token（逐字推送）
        THOUGHT,              // ReAct Thought（中间推理轮完整文本，推送后清空流式区）
        SUB_AGENT_START,      // 子 Agent 开始执行（AgentScope 工具调用开始，即 dispatch 整体开始）
        OBSERVATION,          // 子 Agent 返回观测（dispatch 整体结束后的聚合摘要）
        PLAN,                 // dispatch_parallel_queries 查询计划（含待并行查询的数据源列表）
        SUB_AGENT_RUNNING,    // 单个子查询开始执行（source + businessTag）
        SUB_AGENT_COMPLETE,   // 单个子查询完成（source + statusCode + summary）
        CONFLICTS,            // 冲突检测结果
        ASK_USER,             // 需要运营补充信息
        CONCLUSION,           // 最终结论
        IDLE,                 // 结论已输出，等待用户追问
        STALLED,              // 无进展，强制终止
        ERROR                 // 系统错误
    }

    private Type type;
    private String message;
    private Object payload;

    public static TroubleshootingEvent loopRound(int round) {
        return TroubleshootingEvent.builder()
                .type(Type.LOOP_ROUND)
                .message("第 " + round + " 轮排障推理")
                .payload(round).build();
    }

    public static TroubleshootingEvent memoryLoad(String source) {
        return TroubleshootingEvent.builder()
                .type(Type.MEMORY_LOAD)
                .message("加载知识库: " + source)
                .payload(source).build();
    }

    /** 结论流式 token，前端逐字追加到回答区 */
    public static TroubleshootingEvent textDelta(String delta) {
        return TroubleshootingEvent.builder()
                .type(Type.TEXT_DELTA)
                .message(delta)
                .payload(Map.of("delta", delta != null ? delta : "")).build();
    }

    /** Hook 回调：从 AgentScope PostReasoningEvent 提取的文本 */
    public static TroubleshootingEvent thoughtText(String thought) {
        return TroubleshootingEvent.builder()
                .type(Type.THOUGHT)
                .message(thought)
                .payload(Map.of("thought", thought)).build();
    }

    public static TroubleshootingEvent subAgentStart(String toolName, String businessTag) {
        return TroubleshootingEvent.builder()
                .type(Type.SUB_AGENT_START)
                .message("正在查询 " + toolName)
                .payload(Map.of("tool", toolName, "businessTag", businessTag)).build();
    }

    /** Hook 回调：工具调用结果摘要 */
    public static TroubleshootingEvent observationText(String toolName, String summary) {
        return TroubleshootingEvent.builder()
                .type(Type.OBSERVATION)
                .message(toolName + " 返回: " + summary)
                .payload(Map.of("tool", toolName, "summary", summary)).build();
    }

    public static TroubleshootingEvent conflicts(java.util.List<String> conflicts) {
        return TroubleshootingEvent.builder()
                .type(Type.CONFLICTS)
                .message("发现数据冲突")
                .payload(conflicts).build();
    }

    public static TroubleshootingEvent askUser(String question, String inputType) {
        return TroubleshootingEvent.builder()
                .type(Type.ASK_USER)
                .message(question)
                .payload(Map.of("question", question, "inputType",
                        inputType != null ? inputType : "text")).build();
    }

    public static TroubleshootingEvent conclusion(String conclusionText, FaultCategory faultCategory,
                                                   int confidenceScore, String operationRecordId) {
        // faultCategory 经 @JsonValue 序列化为中文 label；null 兜底 UNKNOWN，统一中文体系
        FaultCategory category = faultCategory != null ? faultCategory : FaultCategory.UNKNOWN;
        return TroubleshootingEvent.builder()
                .type(Type.CONCLUSION)
                .message(conclusionText)
                .payload(Map.of(
                        "faultCategory", category,
                        "confidenceScore", confidenceScore,
                        "conclusionText", conclusionText != null ? conclusionText : "",
                        "operationRecordId", operationRecordId != null ? operationRecordId : "")).build();
    }

    public static TroubleshootingEvent idle() {
        return TroubleshootingEvent.builder()
                .type(Type.IDLE)
                .message("排障结论已生成，可继续追问").build();
    }

    /** dispatch_parallel_queries 发出的查询计划（并行子查询列表）*/
    public static TroubleshootingEvent plan(java.util.List<Map<String, String>> sources) {
        return TroubleshootingEvent.builder()
                .type(Type.PLAN)
                .message("查询计划：并行查询 " + sources.size() + " 个数据源")
                .payload(sources).build();
    }

    /** 单个子查询开始 */
    public static TroubleshootingEvent subAgentRunning(String source, String businessTag) {
        return TroubleshootingEvent.builder()
                .type(Type.SUB_AGENT_RUNNING)
                .message("查询中: " + source + " [" + businessTag + "]")
                .payload(Map.of("source", source, "businessTag",
                        businessTag != null ? businessTag : "")).build();
    }

    /** 单个子查询完成 */
    public static TroubleshootingEvent subAgentComplete(String source, String statusCode, String summary) {
        return TroubleshootingEvent.builder()
                .type(Type.SUB_AGENT_COMPLETE)
                .message(source + ": " + (summary != null ? summary : statusCode))
                .payload(Map.of("source", source,
                        "statusCode", statusCode != null ? statusCode : "unknown",
                        "summary", summary != null ? summary : "")).build();
    }

    public static TroubleshootingEvent stalled() {
        return TroubleshootingEvent.builder()
                .type(Type.STALLED)
                .message("连续两轮无新数据，终止自动排障").build();
    }

    public static TroubleshootingEvent error(String message) {
        return TroubleshootingEvent.builder()
                .type(Type.ERROR).message(message).build();
    }
}
