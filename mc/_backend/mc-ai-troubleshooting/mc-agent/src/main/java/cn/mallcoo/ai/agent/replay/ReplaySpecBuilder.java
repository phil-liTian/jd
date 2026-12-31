package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.agent.tools.ParallelQueryDispatcher.QuerySpec;
import cn.mallcoo.ai.storage.replay.ActualToolCall;
import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;

import java.time.Instant;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/** 从 fixture.toolAudits 解析 QuerySpec，供 ReplaySemiExecutor 使用 */
@Slf4j
public final class ReplaySpecBuilder {

    private static final String FIELD_PLUGIN_CODE = "pluginCode";
    private static final List<String> KNOWN_PARAM_KEYS = List.of(
            "mallId", "bizTag", "businessTag", "userId", "mobile", "plateNo",
            "tableName", "bzRefID", "timeStart", "timeEnd", "timeWindowStart", "timeWindowEnd",
            FIELD_PLUGIN_CODE, "sourceParams"
    );

    private ReplaySpecBuilder() {
    }

    public static List<QuerySpec> buildSpecs(List<ToolAuditSnapshot> audits, ObjectMapper mapper) {
        if (audits == null || audits.isEmpty()) {
            return List.of();
        }
        return audits.stream().map(a -> toSpec(a, mapper)).toList();
    }

    static String resolveSource(ToolAuditSnapshot audit) {
        if (audit.getPluginCode() != null && !audit.getPluginCode().isBlank()) {
            return "plugin";
        }
        return audit.getToolType();
    }

    public static List<ActualToolCall> buildActualCalls(List<ToolAuditSnapshot> audits) {
        if (audits == null || audits.isEmpty()) {
            return List.of();
        }
        return audits.stream().map(a -> ActualToolCall.builder()
                .seq(a.getSeq())
                .tool("query_data_sources")
                .args(Map.of(
                        "businessTag", a.getBusinessTag() != null ? a.getBusinessTag() : "",
                        "sources", List.of(resolveSource(a))))
                .build()).toList();
    }

    private static QuerySpec toSpec(ToolAuditSnapshot audit, ObjectMapper mapper) {
        JsonNode params = parseParams(audit.getRequestParams(), mapper);
        String businessTag = audit.getBusinessTag();
        if (businessTag == null || businessTag.isBlank()) {
            businessTag = textOrNull(params, "bizTag", "businessTag");
        }
        String pluginCode = audit.getPluginCode();
        if (pluginCode == null || pluginCode.isBlank()) {
            pluginCode = textOrNull(params, FIELD_PLUGIN_CODE);
        }
        return new QuerySpec(
                resolveSource(audit),
                businessTag,
                pluginCode,
                textOrNull(params, "userId"),
                textOrNull(params, "mobile"),
                textOrNull(params, "plateNo"),
                textOrNull(params, "tableName"),
                textOrNull(params, "bzRefID"),
                parseInstant(params, "timeStart", "timeWindowStart"),
                parseInstant(params, "timeEnd", "timeWindowEnd"),
                extractSourceParams(params, mapper)
        );
    }

    private static JsonNode parseParams(String requestParams, ObjectMapper mapper) {
        if (requestParams == null || requestParams.isBlank()) {
            return mapper.createObjectNode();
        }
        try {
            return mapper.readTree(requestParams);
        } catch (Exception e) {
            log.warn("解析 requestParams 失败，使用空参数: {}", e.getMessage());
            return mapper.createObjectNode();
        }
    }

    private static String textOrNull(JsonNode node, String... keys) {
        for (String key : keys) {
            JsonNode field = node.get(key);
            if (field != null && !field.isNull() && !field.asText().isBlank()) {
                return field.asText();
            }
        }
        return null;
    }

    private static Instant parseInstant(JsonNode node, String... keys) {
        for (String key : keys) {
            JsonNode field = node.get(key);
            if (field != null && !field.isNull() && !field.asText().isBlank()) {
                try {
                    return Instant.parse(field.asText());
                } catch (Exception e) {
                    log.warn("时间字段 {} 解析失败: {}", key, field.asText());
                }
            }
        }
        return null;
    }

    @SuppressWarnings("unchecked")
    private static Map<String, Object> extractSourceParams(JsonNode params, ObjectMapper mapper) {
        // sourceParams 为按源隔离的专属参数；审计快照里存的是该 source 拆分后的扁平内层对象，
        // 直接作为 sourceParams 透传给 QuerySpec（replay 单 source 维度，无需再按 key 拆分）
        JsonNode explicit = params.get("sourceParams");
        if (explicit != null && explicit.isObject()) {
            return mapper.convertValue(explicit, Map.class);
        }
        // 兼容旧审计快照：pluginParams 旧通道名，或非已知参数平铺（插件动态入参）
        JsonNode legacy = params.get("pluginParams");
        if (legacy != null && legacy.isObject()) {
            return mapper.convertValue(legacy, Map.class);
        }
        Map<String, Object> extras = new HashMap<>();
        Iterator<Map.Entry<String, JsonNode>> fields = params.fields();
        while (fields.hasNext()) {
            Map.Entry<String, JsonNode> entry = fields.next();
            if (!KNOWN_PARAM_KEYS.contains(entry.getKey())) {
                extras.put(entry.getKey(), entry.getValue().isValueNode()
                        ? entry.getValue().asText()
                        : entry.getValue().toString());
            }
        }
        return extras.isEmpty() ? null : extras;
    }
}
