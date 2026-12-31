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

@Slf4j
@Component
public class BizLogQueryTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "biz_log";
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(java.time.ZoneId.of("Asia/Shanghai"));

    @Value("${mallcoo.tools.biz-log-url}")
    private String defaultBizLogUrl;

    @Autowired
    private WebClient.Builder webClientBuilder;

    @Override
    public String getToolType() {
        return TOOL_TYPE;
    }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        BusinessConfig config = configService.getByCode(request.getBusinessTag()).orElseThrow();
        BusinessConfig.BizLogConfig bizLog = config.getBizLogConfig();

        if (bizLog == null) {
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("blocked")
                    .blockReason("业务 " + request.getBusinessTag() + " 未配置业务日志")
                    .entries(List.of()).build();
        }

        // 标准入参必填校验：index/mallId/时间必填；身份维度 userId/mobile/plateNo 至少其一
        // （车场支持无会员按车牌缴费，仅有 plateNo 也应放行）
        String block = validateRequired(request, bizLog);
        if (block != null) {
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("blocked").blockReason(block)
                    .entries(List.of()).build();
        }

        String reqJson = null;
        try {
            WebClient client = buildClient(defaultBizLogUrl, request.getMpSession());
            Object body = buildRequestBody(request, bizLog);
            // 审计入参存实际发给接口的请求体（基类 writeAudit 脱敏截断后写入 requestParams）
            reqJson = objectMapper.writeValueAsString(body);

            JsonNode response = client.post()
                    .bodyValue(body)
                    .retrieve()
                    .bodyToMono(JsonNode.class)
                    .timeout(Duration.ofSeconds(20))
                    .onErrorResume(e -> {
                        log.warn("BizLog request failed for {}: {}", request.getBusinessTag(), e.getMessage());
                        return Mono.empty();
                    })
                    .block();

            if (response == null) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("timeout").entries(List.of())
                        .rawRequest(reqJson).build();
            }

            String tag = request.getBusinessTag();
            // 标准 queryAll/list 契约：{m, e, d:{total, data[]}}
            // 仅当 m==1 且 d.total>0 才算成功有数据；m!=1 读 e 报错；total==0 为未找到数据
            String rawResp = response.toString();
            int m = response.path("m").asInt(-1);
            if (m != 1) {
                String e = response.path("e").asText("");
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(tag)
                        .statusCode("error")
                        .rawError(e.isBlank() ? "业务日志接口调用失败" : e)
                        .rawResponse(rawResp)
                        .rawRequest(reqJson)
                        .entries(List.of()).build();
            }
            int total = response.path("d").path("total").asInt(0);
            if (total <= 0) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(tag)
                        .statusCode("no_data")
                        .blockReason("未找到有效数据")
                        .rawResponse(rawResp)
                        .rawRequest(reqJson)
                        .entries(List.of()).build();
            }
            List<ToolResult.LogEntry> entries = parseStandardResponse(response, tag);
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(tag)
                    .statusCode("success").entries(entries)
                    .hasMore(entries.size() >= 50).totalCount(total)
                    .rawRequest(reqJson).build();

        } catch (Exception e) {
            log.error("BizLog execute error for {}", request.getBusinessTag(), e);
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

    /** 标准入参必填校验：返回 null 表示通过，非 null 为拦截原因 */
    private String validateRequired(ToolRequest req, BusinessConfig.BizLogConfig bizLog) {
        if (bizLog.getIndexPattern() == null || bizLog.getIndexPattern().isBlank())
            return "bizLogConfig 未配置 indexPattern";
        if (req.getMallId() == null)
            return "mallId 缺失（会话未获取到项目ID，请重新登录）";
        if (req.getTimeWindowStart() == null || req.getTimeWindowEnd() == null)
            return "查询时间范围缺失";
        // 车场支持无会员按车牌缴费：plateNo 可单独作为检索维度，不必强要 userId/mobile
        boolean hasIdentity = (req.getUserId() != null && !req.getUserId().isBlank())
                || (req.getMobile() != null && !req.getMobile().isBlank())
                || (req.getPlateNo() != null && !req.getPlateNo().isBlank());
        if (!hasIdentity)
            return "userId/mobile/plateNo 至少需提供一个（停车无会员缴费可仅凭车牌；其他业务请先 ask_user 获取 userId 或 mobile）";
        return null;
    }

    /**
     * 标准 mkassist 请求体，字段必填/非必填按接口契约：
     * 必填：mallId / index / createTimeStart / createTimeEnd；
     * 身份维度：mobile / uid / plateNo 至少其一（有则写入对应字段）
     * 非必填：noPaging / paging / tracingId / bizName
     */
    private Object buildRequestBody(ToolRequest req, BusinessConfig.BizLogConfig bizLog) {
        Map<String, Object> body = new LinkedHashMap<>();
        // 必填
        body.put("mallId", String.valueOf(req.getMallId()));
        body.put("index", bizLog.getIndexPattern());
        body.put("createTimeStart", FMT.format(req.getTimeWindowStart()));
        body.put("createTimeEnd", FMT.format(req.getTimeWindowEnd()));
        if (req.getMobile() != null && !req.getMobile().isBlank()) body.put("mobile", req.getMobile());
        if (req.getUserId() != null && !req.getUserId().isBlank()) body.put("uid", req.getUserId());
        // 非必填
        body.put("noPaging", true);
        Map<String, Object> paging = new LinkedHashMap<>();
        paging.put("size", 50); paging.put("availPage", 0);
        paging.put("index", 0);  paging.put("availCnt", 0);
        body.put("paging", paging);
        body.put("tracingId", "");  // 非必填，trace 关联（跨数据源关联时填充）
        if (bizLog.getBizName() != null && !bizLog.getBizName().isBlank()) body.put("bizName", bizLog.getBizName());
        if (req.getPlateNo() != null && !req.getPlateNo().isBlank()) body.put("plateNo", req.getPlateNo());
        return body;
    }

    /** 标准 mkassist 响应：m==1 且 total>0 已由调用方判定，此处只解析 d.data[] 条目 */
    private List<ToolResult.LogEntry> parseStandardResponse(JsonNode root, String businessTag) {
        List<ToolResult.LogEntry> entries = new ArrayList<>();
        JsonNode dataArray = root.path("d").path("data");
        if (!dataArray.isMissingNode() && dataArray.isArray()) {
            dataArray.forEach(item -> {
                JsonNode entity   = item.path("entity");
                JsonNode header   = entity.path("header");
                JsonNode bodyNode = entity.path("body");
                String desc    = bodyNode.path("desc").asText("");
                String time    = bodyNode.path("createTime").asText("");
                String traceId = header.path("tracingId").asText(null);
                if (!desc.isBlank()) {
                    entries.add(ToolResult.LogEntry.builder()
                            .level(inferLevel(desc)).time(time).service(businessTag)
                            .desc(truncate(desc)).traceId(traceId)
                            .suspect(isSuspect(desc))
                            .rawSnippet(truncate(item.toString()))
                            .build());
                }
            });
        }
        return entries;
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
