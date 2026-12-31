package cn.mallcoo.ai.agent.model;

import lombok.Builder;
import lombok.Data;

import java.util.List;

/** 子 Agent 返回给 Master 的标准化观测结构 */
@Data
@Builder
public class AgentObservation {

    private String agentName;
    private String businessTag;
    private String statusCode;   // success / no_data / error / not_implemented

    private List<AnomalyItem> anomalies;
    private String summary;      // 子 Agent LLM 清洗后的摘要

    @Data
    @Builder
    public static class AnomalyItem {
        /** ERROR / WARN / INFO */
        private String level;
        private String time;
        private String service;
        private String desc;
        private String traceId;
        /** true = 疑似线索，不确定，交 Master 校验 */
        private boolean suspect;
        /** 用于 Master 结论溯源的原始片段引用 */
        private String rawSnippet;
    }
}
