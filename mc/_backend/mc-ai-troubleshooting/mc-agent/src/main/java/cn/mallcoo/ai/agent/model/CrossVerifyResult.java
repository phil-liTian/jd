package cn.mallcoo.ai.agent.model;

import java.util.List;

/**
 * 多数据源交叉验证结果。
 * - conflicts：数据源结果不一致的描述（如有数据源 vs 失败源）
 * - corroboratingSources：有有效数据的源数量（≥2 表示多源佐证）
 * - hasTraceIdLink：是否存在跨源相同 traceId（强佐证，链路可串联）
 * - linkedTraceIds：跨源相同的 traceId 列表
 */
public record CrossVerifyResult(
        List<String> conflicts,
        int corroboratingSources,
        boolean hasTraceIdLink,
        List<String> linkedTraceIds
) {}
