package cn.mallcoo.ai.tools.model;

import lombok.Builder;
import lombok.Data;

import java.util.List;

/** 所有 FunctionTool 返回给子 Agent 的标准结构体 */
@Data
@Builder(toBuilder = true)
public class ToolResult {

    private String toolType;
    private String businessTag;
    private String statusCode;      // success / blocked / timeout / circuit_open / error / not_implemented
    private String blockReason;

    private List<LogEntry> entries;
    private boolean hasMore;
    private int totalCount;

    private String rawError;

    /** 接口原始响应（JSON 字符串，用于 no_data/error 时审计留存，success 时一般不填） */
    private String rawResponse;

    /** 实际发给外部接口的请求体（JSON 字符串，由子类在 executeInternal 设置；基类审计时脱敏截断后存入 requestParams） */
    private String rawRequest;

    @Data
    @Builder(toBuilder = true)
    public static class LogEntry {
        /** ERROR / WARN / INFO */
        private String level;
        private String time;
        private String service;
        /** 脱敏后的业务描述 */
        private String desc;
        /** traceId（如有） */
        private String traceId;
        /** 疑似关键线索（不丢弃，交 Master 校验） */
        private boolean suspect;
        /** 原始 JSON（截断后），用于结论溯源锚点 */
        private String rawSnippet;
    }
}
