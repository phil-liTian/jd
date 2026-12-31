package cn.mallcoo.ai.tools.impl;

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
 * 链路追踪查询工具。
 * 标准入参：{systemId(必填), startTime/endTime(必填,跨度≤1天), plateNo(可空), searchReq(可空), url(可空)}
 * 返回契约：{m, e, d:{TracingLogBoxList:[]}}，解析规则同 BizLog（m==1 判成功，m!=1 读 e 报错）。
 */
@Slf4j
@Component
public class TraceSearchTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "trace";
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(java.time.ZoneId.of("Asia/Shanghai"));

    @Value("${mallcoo.tools.trace-url}")
    private String defaultTraceUrl;

    @Autowired
    private WebClient.Builder webClientBuilder;

    @Override
    public String getToolType() {
        return TOOL_TYPE;
    }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        // 标准入参必填校验：systemId / startTime / endTime 必填，时间跨度≤1天
        List<String> systemIds = request.getServiceNames() != null ? request.getServiceNames() : List.of();
        if (systemIds.isEmpty()) {
            return blocked(request, "traceConfig 未配置 services（systemId）");
        }
        if (request.getTimeWindowStart() == null || request.getTimeWindowEnd() == null) {
            return blocked(request, "查询时间范围缺失");
        }
        Duration span = Duration.between(request.getTimeWindowStart(), request.getTimeWindowEnd());
        if (span.isNegative() || span.toHours() > 24) {
            return blocked(request, "trace 查询时间跨度不能超过 1 天");
        }

        String reqJson = null;
        try {
            WebClient client = buildClient(defaultTraceUrl, request.getMpSession());
            // 多 systemId 逐个调用，合并 TracingLogBoxList（trace 接口单次只接受一个 systemId）
            List<ToolResult.LogEntry> allEntries = new ArrayList<>();
            List<String> errors = new ArrayList<>();
            List<Object> reqBodies = new ArrayList<>();
            for (String systemId : systemIds) {
                Object body = buildRequestBody(request, systemId);
                reqBodies.add(body);
                JsonNode response = client.post()
                        .bodyValue(body)
                        .retrieve()
                        .bodyToMono(JsonNode.class)
                        .timeout(Duration.ofSeconds(20))
                        .onErrorResume(e -> {
                            log.warn("Trace request failed systemId={}: {}", systemId, e.getMessage());
                            return Mono.empty();
                        })
                        .block();
                if (response == null) {
                    errors.add(systemId + ":timeout");
                    continue;
                }
                // 标准 {m,e,d} 契约：m==1 判成功，m!=1 读 e 报错（与 BizLog 一致）
                int m = response.path("m").asInt(-1);
                if (m != 1) {
                    String e = response.path("e").asText("");
                    errors.add(systemId + ":" + (e.isBlank() ? "m=" + m : e));
                    continue;
                }
                JsonNode boxes = response.path("d").path("TracingLogBoxList");
                if (boxes.isArray()) {
                    for (JsonNode box : boxes) {
                        ToolResult.LogEntry entry = parseBox(box, request.getBusinessTag());
                        if (entry != null) allEntries.add(entry);
                    }
                }
            }

            // 审计入参存实际发给接口的请求体（多 systemId 为数组）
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
                        .statusCode("no_data").blockReason("业务日志为空")
                        .rawRequest(reqJson).entries(List.of()).build();
            }
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("success").entries(allEntries)
                    .hasMore(allEntries.size() >= 50).totalCount(allEntries.size())
                    .rawRequest(reqJson).build();

        } catch (Exception e) {
            log.error("Trace execute error for {}", request.getBusinessTag(), e);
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
     * 标准请求体：
     * 必填：systemId / startTime / endTime
     * 可空：searchReq（关键检索，空格隔开）/ url（接口名，由 LLM 经 sourceParams["trace"]["url"] 传入）
     * searchReq 取值优先级：mallId 与 plateNo 优先入列（车场强标识，plateNo 不再单独入 body）；
     * 二者均无时取 userId，userId 也无值再用 mobile，保证单次检索只用一种维度的关键词。
     * url 不走硬拼：方法名/入参定义存在 businessRulesMd（MasterAgent 记忆层注入提示词），
     * LLM 据此经 sourceParams 传入具体方法对应的 url；未传则按 systemId+时间窗全量查。
     */
    private Object buildRequestBody(ToolRequest req, String systemId) {
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("systemId", systemId);
        body.put("startTime", FMT.format(req.getTimeWindowStart()));
        body.put("endTime", FMT.format(req.getTimeWindowEnd()));
        // searchReq：关键检索，按优先级取值——mallId/plateNo 优先（车场强标识），
        // 二者均无时退到 userId，userId 也无值再用 mobile；plateNo 不再单独入 body，统一走关键词搜索
        List<String> keywords = new ArrayList<>();
        if (req.getMallId() != null) {
            keywords.add(String.valueOf(req.getMallId()));
        }
        if (req.getPlateNo() != null && !req.getPlateNo().isBlank()) {
            keywords.add(req.getPlateNo());
        }
        if (keywords.isEmpty()) {
            if (req.getUserId() != null && !req.getUserId().isBlank()) {
                keywords.add(req.getUserId());
            } else if (req.getMobile() != null && !req.getMobile().isBlank()) {
                keywords.add(req.getMobile());
            }
        }
        if (!keywords.isEmpty()) body.put("searchReq", String.join(" ", keywords));
        // url：接口名，由 LLM 经 sourceParams["trace"] 传入（业务规则文档定义了 systemId 下的方法名）；
        // 未传则不注入，按 systemId+时间窗+searchReq 全量查
        Map<String, Object> sp = req.getSourceParams();
        if (sp != null) {
            Object url = sp.get("url");
            if (url != null && !String.valueOf(url).isBlank()) {
                body.put("url", String.valueOf(url));
            }
        }
        return body;
    }

    /**
     * 解析 TracingLogBoxList 单项为 LogEntry。
     * 异常判断优先用结构化字段（IsException / IsSuccess / Code），desc 文本匹配仅作补充。
     * TracingLogBoxList 结构：{TraceId, IsException, TracingLogList[{IsSuccess, IsException, Code, InvokeID, ...}]}
     */
    private ToolResult.LogEntry parseBox(JsonNode box, String businessTag) {
        // 1. 从顶层 box 取结构化信号
        boolean topException = box.path("IsException").asBoolean(false);
        String traceId = box.path("TraceId").asText(null);
        String time = box.path("StartTime").asText("");

        // 2. 遍历 TracingLogList，找到最严重的子调用状态
        boolean hasFailed = topException;
        boolean hasSuspect = false;
        String invokeId = null;
        JsonNode logList = box.path("TracingLogList");
        if (logList.isArray()) {
            for (JsonNode log : logList) {
                if (log.path("IsException").asBoolean(false) || !log.path("IsSuccess").asBoolean(true)) {
                    hasFailed = true;
                }
                String code = log.path("Code").asText("1");
                if (!"1".equals(code)) {
                    hasFailed = true;
                }
                if (invokeId == null) {
                    invokeId = log.path("InvokeID").asText(null);
                }
            }
        }

        // 3. desc：优先取 InvokeID（更直观），补充 desc 文本
        String desc = invokeId != null ? invokeId : "";
        if (desc.isBlank()) {
            // 兼容旧结构 entity.body.desc
            JsonNode entity = box.path("entity");
            desc = entity.path("body").path("desc").asText("");
        }
        if (desc.isBlank()) desc = box.toString();

        // 4. level / suspect：结构化字段优先，desc 文本仅作补充
        String level = inferLevel(desc, hasFailed);
        boolean suspect = isSuspect(desc, hasFailed, hasSuspect);

        return ToolResult.LogEntry.builder()
                .level(level).time(time).service(businessTag)
                .desc(truncate(desc)).traceId(traceId)
                .suspect(suspect)
                .rawSnippet(truncate(box.toString()))
                .build();
    }

    private ToolResult blocked(ToolRequest req, String reason) {
        return ToolResult.builder()
                .toolType(TOOL_TYPE).businessTag(req.getBusinessTag())
                .statusCode("blocked").blockReason(reason)
                .entries(List.of()).build();
    }

    /**
     * 推断日志级别：结构化信号优先，desc 文本仅作补充。
     * hasFailed 来自 IsException/IsSuccess/Code 的结构化判断，为 true 时直接返回 ERROR。
     * desc 文本匹配仅在无结构化信号时启用，且中文关键词比英文关键词更可靠
     * （英文 error/fail/exception 等易出现在方法名/配置项名中导致误判）。
     */
    private String inferLevel(String desc, boolean hasFailed) {
        if (hasFailed) return "ERROR";
        if (desc == null) return "INFO";
        String lower = desc.toLowerCase();
        // 仅用中文关键词做文本补充判断，避免方法名中的英文关键词误判
        if (lower.contains("失败") || lower.contains("异常") || lower.contains("超时")) return "ERROR";
        if (lower.contains("重试")) return "WARN";
        return "INFO";
    }

    /**
     * 判断是否可疑：结构化信号优先，desc 文本仅作补充。
     * 原逻辑纯靠 desc 中的 retry/fallback/降级/兜底 等词，易误判（方法名、配置项名中常含这些词）。
     * 现改为：hasFailed 时一律标记 suspect；否则仅用中文关键词补充。
     */
    private boolean isSuspect(String desc, boolean hasFailed, boolean hasSuspect) {
        if (hasFailed) return true;
        if (desc == null) return false;
        String lower = desc.toLowerCase();
        // 仅用中文关键词，避免英文方法名/配置项名中的 fallback/retry/timeout 误判
        return lower.contains("降级") || lower.contains("兜底") || lower.contains("重试");
    }
}
