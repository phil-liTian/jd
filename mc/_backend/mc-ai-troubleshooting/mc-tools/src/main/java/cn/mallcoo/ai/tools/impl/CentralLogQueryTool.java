package cn.mallcoo.ai.tools.impl;

import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.tools.base.AbstractFunctionTool;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import com.fasterxml.jackson.databind.JsonNode;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.web.reactive.function.client.WebClient;
import reactor.core.publisher.Mono;

import java.time.Duration;
import java.time.format.DateTimeFormatter;
import java.util.*;

/**
 * 集中式日志（ELK）查询工具。
 *
 * 接口契约（POST mallcoo.tools.central-log-url = /api/bizlog/userQuery/getBasicInfoList）：
 *   请求：{msg, noPaging:true, level, appName(必填), createTimeStart(必填), createTimeEnd(必填), paging}
 *   响应：{m:1, e:"", d:{paging, data:[]}}  —— 与同前缀的 getTraceLogs 同属 {m,e,d} 体系
 *
 * 多 appName：单次只接受一个 appName，按 TraceSearchTool 范式逐个调用合并 entries。
 * data[] 条目结构未固定，采用防御性解析：先试 entity.body 范式（与 getTraceLogs 一致），
 * 再试扁平字段（createTime/level/msg/desc/tracingId），均无则兜底整 JSON。
 */
@Slf4j
@Component
public class CentralLogQueryTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "central_log";
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(java.time.ZoneId.of("Asia/Shanghai"));

    @Value("${mallcoo.tools.central-log-url}")
    private String defaultCentralLogUrl;

    @Autowired
    private WebClient.Builder webClientBuilder;

    @Override
    public String getToolType() {
        return TOOL_TYPE;
    }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        BusinessConfig config = configService.getByCode(request.getBusinessTag()).orElseThrow();
        BusinessConfig.CentralLogConfig centralLog = config.getCentralLogConfig();

        if (centralLog == null || Boolean.FALSE.equals(centralLog.getEnabled())) {
            return blocked(request, "业务 " + request.getBusinessTag() + " 未启用集中式日志");
        }
        List<String> appNames = request.getAppNames() != null ? request.getAppNames() : List.of();
        if (appNames.isEmpty()) {
            return blocked(request, "centralLogConfig 未配置 services（appName）");
        }
        if (request.getTimeWindowStart() == null || request.getTimeWindowEnd() == null) {
            return blocked(request, "查询时间范围缺失");
        }

        String reqJson = null;
        try {
            WebClient client = buildClient(defaultCentralLogUrl, request.getMpSession());
            // 多 appName 逐个调用，合并 data[]（接口单次只接受一个 appName）
            List<ToolResult.LogEntry> allEntries = new ArrayList<>();
            List<String> errors = new ArrayList<>();
            List<Object> reqBodies = new ArrayList<>();
            for (String appName : appNames) {
                Object body = buildRequestBody(request, appName);
                reqBodies.add(body);
                JsonNode response = client.post()
                        .bodyValue(body)
                        .retrieve()
                        .bodyToMono(JsonNode.class)
                        .timeout(Duration.ofSeconds(20))
                        .onErrorResume(e -> {
                            log.warn("CentralLog request failed appName={}: {}", appName, e.getMessage());
                            return Mono.empty();
                        })
                        .block();
                if (response == null) {
                    errors.add(appName + ":timeout");
                    continue;
                }
                // 标准 {m,e,d} 契约：m==1 判成功，m!=1 读 e 报错（与 BizLog/Trace 一致）
                int m = response.path("m").asInt(-1);
                if (m != 1) {
                    String e = response.path("e").asText("");
                    errors.add(appName + ":" + (e.isBlank() ? "m=" + m : e));
                    continue;
                }
                JsonNode data = response.path("d").path("data");
                if (data.isArray()) {
                    for (JsonNode item : data) {
                        ToolResult.LogEntry entry = parseEntry(item, request.getBusinessTag(), appName);
                        if (entry != null) allEntries.add(entry);
                    }
                }
            }

            // 审计入参存实际发给接口的请求体（多 appName 为数组）
            try { reqJson = objectMapper.writeValueAsString(reqBodies); } catch (Exception ignored) {}

            if (allEntries.isEmpty()) {
                if (!errors.isEmpty()) {
                    return ToolResult.builder()
                            .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                            .statusCode("error").rawError(String.join("; ", errors))
                            .rawRequest(reqJson).entries(List.of()).build();
                }
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("no_data").blockReason("集中式日志为空")
                        .rawRequest(reqJson).entries(List.of()).build();
            }
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("success").entries(allEntries)
                    .hasMore(allEntries.size() >= 50).totalCount(allEntries.size())
                    .rawRequest(reqJson).build();

        } catch (Exception e) {
            log.error("CentralLog execute error for {}", request.getBusinessTag(), e);
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("error").rawError(e.getMessage()).rawRequest(reqJson)
                    .entries(List.of()).build();
        }
    }

    private WebClient buildClient(String fullUrl, String mpSession) {
        WebClient.Builder builder = webClientBuilder.clone()
                .baseUrl(fullUrl)
                .defaultHeader(HttpHeaders.CONTENT_TYPE, MediaType.APPLICATION_JSON_VALUE);
        if (mpSession != null && !mpSession.isBlank()) {
            builder.defaultHeader(HttpHeaders.COOKIE, "mp_session=" + mpSession);
        }
        return builder.build();
    }

    /**
     * 标准请求体（按 getBasicInfoList 契约）：
     * 必填：appName / createTimeStart / createTimeEnd
     * 可空：msg（模糊搜索）/ level（只关注 info,error，留空取全部）/ noPaging / paging
     */
    private Object buildRequestBody(ToolRequest req, String appName) {
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("msg", "");
        body.put("noPaging", true);
        body.put("level", "");
        body.put("appName", appName);
        body.put("createTimeStart", FMT.format(req.getTimeWindowStart()));
        body.put("createTimeEnd", FMT.format(req.getTimeWindowEnd()));
        Map<String, Object> paging = new LinkedHashMap<>();
        paging.put("size", 50); paging.put("availPage", 0);
        paging.put("index", 0);  paging.put("availCnt", 0);
        body.put("paging", paging);
        return body;
    }

    /**
     * 防御性解析单条日志：data[] 项结构未固定，按优先级尝试字段。
     * 1) entity.body.desc / entity.body.createTime / entity.header.tracingId（与 getTraceLogs 同范式）
     * 2) 扁平字段：desc=msg|message|desc|content / time=createTime|timestamp|time / traceId=tracingId|traceId / level=level
     * 3) 兜底：desc=整 JSON
     */
    private ToolResult.LogEntry parseEntry(JsonNode item, String businessTag, String appName) {
        JsonNode entity = item.path("entity");
        JsonNode bodyNode = entity.path("body");
        JsonNode header = entity.path("header");

        String desc = firstNonBlank(
                bodyNode.path("desc").asText(""),
                item.path("msg").asText(""),
                item.path("message").asText(""),
                item.path("desc").asText(""),
                item.path("content").asText(""));
        String time = firstNonBlank(
                bodyNode.path("createTime").asText(""),
                item.path("createTime").asText(""),
                item.path("timestamp").asText(""),
                item.path("time").asText(""));
        String traceId = firstNonBlank(
                header.path("tracingId").asText(""),
                item.path("tracingId").asText(""),
                item.path("traceId").asText(""));
        String level = firstNonBlank(
                bodyNode.path("level").asText(""),
                item.path("level").asText(""));

        if (desc.isBlank()) desc = item.toString();
        String finalDesc = desc;
        String resolvedLevel = level.isBlank() ? inferLevel(finalDesc) : level.toUpperCase();

        return ToolResult.LogEntry.builder()
                .level(resolvedLevel).time(time).service(appName)
                .desc(truncate(finalDesc)).traceId(traceId)
                .suspect(isSuspect(finalDesc))
                .rawSnippet(truncate(item.toString()))
                .build();
    }

    private static String firstNonBlank(String... vals) {
        for (String v : vals) if (v != null && !v.isBlank()) return v;
        return "";
    }

    private ToolResult blocked(ToolRequest req, String reason) {
        return ToolResult.builder()
                .toolType(TOOL_TYPE).businessTag(req.getBusinessTag())
                .statusCode("blocked").blockReason(reason)
                .entries(List.of()).build();
    }

    private String inferLevel(String desc) {
        if (desc == null) return "INFO";
        String lower = desc.toLowerCase();
        if (lower.contains("error") || lower.contains("fail") || lower.contains("exception")
                || lower.contains("失败") || lower.contains("异常")) return "ERROR";
        if (lower.contains("warn") || lower.contains("超时") || lower.contains("重试")) return "WARN";
        return "INFO";
    }

    private boolean isSuspect(String desc) {
        if (desc == null) return false;
        String lower = desc.toLowerCase();
        return lower.contains("retry") || lower.contains("fallback")
                || lower.contains("降级") || lower.contains("兜底")
                || (lower.contains("timeout") && !lower.contains("error"));
    }
}
