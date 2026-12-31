package cn.mallcoo.ai.tools.base;

import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.document.QueryAudit;
import cn.mallcoo.ai.storage.document.ToolRateLimit;
import cn.mallcoo.ai.storage.repository.QueryAuditRepository;
import cn.mallcoo.ai.storage.repository.ToolRateLimitRepository;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;

import java.time.Duration;
import java.time.Instant;
import java.util.List;
import java.util.Optional;
import java.util.regex.Pattern;

/**
 * 所有 FunctionTool 的公共基类。
 * 负责：参数校验、脱敏、限流熔断（Task 16）、审计埋点、一级降噪。
 */
@Slf4j
public abstract class AbstractFunctionTool {

    private static final int MAX_ENTRIES = 50;
    // Circuit breaker: recheck after 60s OPEN
    private static final Duration CIRCUIT_OPEN_TTL = Duration.ofSeconds(60);
    // 连续失败阈值：仅接口真故障（error/timeout）累计达此次数才熔断；no_data 属接口正常返回但无数据，不计
    private static final int CIRCUIT_BREAKER_THRESHOLD = 10;

    /** 截断阈值：字符串长度超过此值时执行截断，≤此值原样返回 */
    private static final int TRUNCATE_THRESHOLD = 20000;
    /** 首尾截断模式：超出阈值时保留的前部字符数 */
    private static final int TRUNCATE_HEAD = 16000;
    /** 首尾截断模式：超出阈值时保留的尾部字符数 */
    private static final int TRUNCATE_TAIL = 4000;

    private static final Pattern MOBILE_PATTERN = Pattern.compile("1[3-9]\\d{9}");
    private static final Pattern UID_PATTERN    = Pattern.compile("(?i)(uid|userId)[=:\\s]+\\d+");
    private static final Pattern TOKEN_PATTERN  = Pattern.compile("(?i)(token|bearer)[=:\\s]+[A-Za-z0-9._\\-]{10,}");
    private static final Pattern COUPON_PATTERN = Pattern.compile("(?i)(coupon|voucherCode)[=:\\s]+[A-Za-z0-9]{6,}");

    /** 短语类噪声：子串匹配即可 */
    private static final List<String> NOISE_PHRASES = List.of(
            "heartbeat", "health_check", "GC overhead", "CPU usage",
            "disk usage", "memory usage", "scheduled task success",
            "keepalive"
    );
    /**
     * 短词噪声必须整词匹配：否则 "ping" 会误伤会员档案字段 ShoppingInterestList
     *（shop**ping**…），导致插件 success 却 entries 被滤空，主模型看不到 UID。
     */
    private static final Pattern NOISE_WORD_RE = Pattern.compile(
            "(?i)(?<![a-z0-9_])(ping|pong|metrics)(?![a-z0-9_])");

    @Autowired protected BusinessConfigService configService;
    @Autowired protected QueryAuditRepository auditRepository;
    @Autowired protected ToolRateLimitRepository rateLimitRepository;
    @Autowired protected ObjectMapper objectMapper;
    @Autowired(required = false)
    private List<AuditWriteGuard> auditWriteGuards;

    public abstract String getToolType();

    /** 全局工具（如 server_health）可覆写此方法返回 false，跳过 businessTag 和 BusinessConfig 校验 */
    protected boolean requiresBusinessConfig() { return true; }

    public ToolResult execute(ToolRequest request) {
        Instant start = Instant.now();
        ToolResult result;

        try {
            // 1. Parameter validation
            String validationError = validate(request);
            if (validationError != null) {
                result = blocked(request, validationError);
                writeAudit(request, result, elapsed(start));
                return result;
            }

            // 2. Circuit breaker check (Task 16)
            String limitKey = buildLimitKey(request);
            Optional<ToolRateLimit> limitOpt = rateLimitRepository.findByKey(limitKey);
            if (limitOpt.isPresent()) {
                ToolRateLimit limit = limitOpt.get();
                if ("OPEN".equals(limit.getCircuitState())) {
                    // Check if OPEN TTL expired → try HALF_OPEN
                    if (limit.getCircuitOpenAt() != null &&
                            Instant.now().isAfter(limit.getCircuitOpenAt().plus(CIRCUIT_OPEN_TTL))) {
                        limit.setCircuitState("HALF_OPEN");
                        limit.setUpdatedAt(Instant.now());
                        rateLimitRepository.save(limit);
                        log.info("[CircuitBreaker] {} HALF_OPEN probe for {}", getToolType(), limitKey);
                    } else {
                        result = blocked(request, "熔断器 OPEN: " + limitKey);
                        result = result.toBuilder().statusCode("circuit_open").build();
                        writeAudit(request, result, elapsed(start));
                        return result;
                    }
                }
            }

            // 3. Execute actual query
            result = executeInternal(request);

            // 4. Update circuit state based on result (Task 16)
            updateCircuitState(limitKey, request, result);

            // 5. First-level noise filtering（插件是结构化业务数据，不做日志噪声过滤）
            if (result.getEntries() != null && !"plugin".equals(getToolType())) {
                List<ToolResult.LogEntry> filtered = result.getEntries().stream()
                        .filter(e -> !isNoise(e.getDesc()))
                        .limit(MAX_ENTRIES)
                        .toList();
                boolean hadMore = result.isHasMore() || filtered.size() < result.getEntries().size();
                result = result.toBuilder().entries(filtered).hasMore(hadMore).build();
            } else if (result.getEntries() != null && result.getEntries().size() > MAX_ENTRIES) {
                result = result.toBuilder()
                        .entries(result.getEntries().stream().limit(MAX_ENTRIES).toList())
                        .hasMore(true)
                        .build();
            }

            // 6. Desensitize
            if (result.getEntries() != null) {
                result = result.toBuilder()
                        .entries(result.getEntries().stream().map(this::desensitize).toList())
                        .build();
            }

        } catch (Exception e) {
            log.error("Tool {} execute failed for businessTag={}", getToolType(), request.getBusinessTag(), e);
            result = ToolResult.builder()
                    .toolType(getToolType()).businessTag(request.getBusinessTag())
                    .statusCode("error").rawError(e.getMessage()).entries(List.of())
                    .build();
            recordFailure(buildLimitKey(request), request, CIRCUIT_BREAKER_THRESHOLD);
        }

        writeAudit(request, result, elapsed(start));
        return result;
    }

    protected abstract ToolResult executeInternal(ToolRequest request);

    // -----------------------------------------------------------------------
    // Circuit breaker helpers (Task 16)
    // -----------------------------------------------------------------------

    private String buildLimitKey(ToolRequest req) {
        return req.getChannelId() + ":" + req.getBusinessTag() + ":" + getToolType();
    }

    private void updateCircuitState(String limitKey, ToolRequest req, ToolResult result) {
        String code = result.getStatusCode();
        if (isHealthyStatus(code)) {
            // 接口正常返回（success 有数据 / no_data 无匹配数据但接口成功响应）：清零失败计数，关闭熔断
            // no_data 表示接口已成功响应、仅无匹配数据，属正常情况，不应维持熔断态
            rateLimitRepository.findByKey(limitKey).ifPresent(limit -> {
                limit.setFailureCount(0);
                limit.setCircuitState("CLOSED");
                limit.setUpdatedAt(Instant.now());
                rateLimitRepository.save(limit);
            });
        } else if (!"blocked".equals(code) && !"circuit_open".equals(code)) {
            // 非健康且非未实际调用（blocked/circuit_open）→ 计失败
            // error/timeout 是接口真故障；null/未知状态码兜底计入（保守，宁熔断勿漏）
            recordFailure(limitKey, req, CIRCUIT_BREAKER_THRESHOLD);
        }
    }

    /** 接口正常返回：success（有数据）/ no_data（无匹配数据但接口成功响应）→ 视为健康，清零熔断计数 */
    private boolean isHealthyStatus(String code) {
        return "success".equals(code) || "no_data".equals(code);
    }

    private void recordFailure(String limitKey, ToolRequest req, int threshold) {
        ToolRateLimit limit = rateLimitRepository.findByKey(limitKey)
                .orElseGet(() -> ToolRateLimit.builder()
                        .key(limitKey)
                        .channelId(req.getChannelId())
                        .businessTag(req.getBusinessTag())
                        .toolType(getToolType())
                        .failureCount(0)
                        .circuitState("CLOSED")
                        .updatedAt(Instant.now())
                        .build());

        int newCount = (limit.getFailureCount() == null ? 0 : limit.getFailureCount()) + 1;
        limit.setFailureCount(newCount);
        limit.setLastFailureAt(Instant.now());
        limit.setUpdatedAt(Instant.now());

        if (newCount >= threshold && !"OPEN".equals(limit.getCircuitState())) {
            limit.setCircuitState("OPEN");
            limit.setCircuitOpenAt(Instant.now());
            log.warn("[CircuitBreaker] {} OPEN for key={} after {} failures", getToolType(), limitKey, newCount);
        }
        rateLimitRepository.save(limit);
    }

    // -----------------------------------------------------------------------
    // Validation, noise, desensitize, audit
    // -----------------------------------------------------------------------

    private String validate(ToolRequest request) {
        if (requiresBusinessConfig()) {
            if (request.getBusinessTag() == null || request.getBusinessTag().isBlank()) {
                return "businessTag 不能为空";
            }
            Optional<BusinessConfig> config = configService.getByCode(request.getBusinessTag());
            if (config.isEmpty()) {
                return "未找到业务配置: " + request.getBusinessTag();
            }
        }
        if (request.getTimeWindowStart() != null && request.getTimeWindowEnd() != null) {
            // 时间窗口上限由 DataSourceTools.clampStart 在入参阶段按 source 收束
            // （operate_log 90 天，其它源不收束），工具层不再重复校验，避免与「默认今天 08:00 起」的需求冲突
            Duration window = Duration.between(request.getTimeWindowStart(), request.getTimeWindowEnd());
            if (window.isNegative()) {
                return "查询时间窗口非法：startTime 晚于 endTime";
            }
        }
        return null;
    }

    private ToolResult blocked(ToolRequest request, String reason) {
        return ToolResult.builder()
                .toolType(getToolType()).businessTag(request.getBusinessTag())
                .statusCode("blocked").blockReason(reason).entries(List.of())
                .build();
    }

    private boolean isNoise(String text) {
        if (text == null) return false;
        String lower = text.toLowerCase();
        if (NOISE_PHRASES.stream().anyMatch(kw -> lower.contains(kw.toLowerCase()))) {
            return true;
        }
        return NOISE_WORD_RE.matcher(text).find();
    }

    private ToolResult.LogEntry desensitize(ToolResult.LogEntry entry) {
        return entry.toBuilder()
                .desc(mask(entry.getDesc()))
                .rawSnippet(entry.getRawSnippet() != null ? mask(entry.getRawSnippet()) : null)
                .build();
    }

    private String mask(String text) {
        if (text == null) return null;
        text = MOBILE_PATTERN.matcher(text).replaceAll("***MOBILE***");
        text = UID_PATTERN.matcher(text).replaceAll("$1=***UID***");
        text = TOKEN_PATTERN.matcher(text).replaceAll("$1=***TOKEN***");
        text = COUPON_PATTERN.matcher(text).replaceAll("$1=***COUPON***");
        return text;
    }

    private void writeAudit(ToolRequest req, ToolResult result, long durationMs) {
        if (shouldSkipAudit()) {
            return;
        }
        try {
            auditRepository.save(QueryAudit.builder()
                    .requestId(req.getRequestId()).sessionId(req.getSessionId())
                    .channelId(req.getChannelId()).toolType(getToolType())
                    .businessTag(req.getBusinessTag()).serviceNames(req.getServiceNames())
                    .timeWindowStart(req.getTimeWindowStart()).timeWindowEnd(req.getTimeWindowEnd())
                    .mallId(req.getMallId())
                    .operatorId(req.getOperatorId()).operatorName(req.getOperatorName())
                    .userId(req.getUserId())
                    .mobile(req.getMobile() != null ? mask(req.getMobile()) : null)
                    .requestParams(buildRequestParams(req, result))
                    .responseSnapshot(buildResponseSnapshot(result))
                    .statusCode(result.getStatusCode()).blockReason(result.getBlockReason())
                    .resultCount(result.getEntries() != null ? result.getEntries().size() : 0)
                    .hasMore(result.isHasMore()).durationMs(durationMs)
                    .errorMessage(result.getRawError()).createdAt(Instant.now())
                    .build());
        } catch (Exception e) {
            log.error("Failed to write audit for tool={} business={}: {}",
                    getToolType(), req.getBusinessTag(), e.getMessage(), e);
        }
    }

    /**
     * 审计入参：优先记录工具实际发给外部接口的请求体（脱敏 + 截断），
     * 未实际发请求（blocked/circuit_open/validate 失败）时回退到查询维度字段抽取。
     */
    private String buildRequestParams(ToolRequest req, ToolResult result) {
        String rawReq = result.getRawRequest();
        if (rawReq != null && !rawReq.isBlank()) {
            String masked = mask(rawReq);
            return masked.length() > TRUNCATE_THRESHOLD ? masked.substring(0, TRUNCATE_THRESHOLD) + "...[truncated]" : masked;
        }
        try {
            var map = new java.util.LinkedHashMap<String, Object>();
            if (req.getMallId()      != null) map.put("mallId",    req.getMallId());
            if (req.getBusinessTag() != null) map.put("bizTag",    req.getBusinessTag());
            if (req.getUserId()      != null) map.put("userId",    req.getUserId());
            if (req.getMobile()      != null) map.put("mobile",    mask(req.getMobile()));
            if (req.getTimeWindowStart() != null) map.put("timeStart", req.getTimeWindowStart().toString());
            if (req.getTimeWindowEnd()   != null) map.put("timeEnd",   req.getTimeWindowEnd().toString());
            return map.isEmpty() ? null : objectMapper.writeValueAsString(map);
        } catch (Exception e) {
            return null;
        }
    }

    private String buildResponseSnapshot(ToolResult result) {
        try {
            if ("success".equals(result.getStatusCode()) && result.getEntries() != null && !result.getEntries().isEmpty()) {
                List<ToolResult.LogEntry> preview = result.getEntries().stream().limit(3).toList();
                String json = objectMapper.writeValueAsString(preview);
                return json.length() > TRUNCATE_THRESHOLD ? json.substring(0, TRUNCATE_THRESHOLD) + "...[truncated]" : json;
            }
            // no_data / error / timeout 等：留存原始响应，便于审计回溯失败原因
            if (result.getRawResponse() != null && !result.getRawResponse().isBlank()) {
                String raw = result.getRawResponse();
                return raw.length() > TRUNCATE_THRESHOLD ? raw.substring(0, TRUNCATE_THRESHOLD) + "...[truncated]" : raw;
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }

    private long elapsed(Instant start) {
        return Duration.between(start, Instant.now()).toMillis();
    }

    private boolean shouldSkipAudit() {
        if (auditWriteGuards == null || auditWriteGuards.isEmpty()) {
            return false;
        }
        return auditWriteGuards.stream().anyMatch(AuditWriteGuard::skipAudit);
    }

    /**
     * 单条 desc 截断（日志类工具用）：≤TRUNCATE_THRESHOLD 字符直接返回，超出保留前 TRUNCATE_HEAD + 后 TRUNCATE_TAIL，
     * 兼顾首尾上下文。原阈值 1200 过严，错误堆栈/业务上下文常落在中间被丢，导致 LLM 清洗后信息不足。
     */
    protected String truncate(String text) {
        if (text == null) return null;
        if (text.length() <= TRUNCATE_THRESHOLD) return text;
        return text.substring(0, TRUNCATE_HEAD) + "\n...[truncated]...\n" + text.substring(text.length() - TRUNCATE_TAIL);
    }

    /**
     * 指定上限的截断（插件等结构化 JSON 用）：≤maxLen 直接返回，超出只保留前 maxLen 字符。
     * 采用「前 N 截断」而非「前+后」：JSON 尾部是闭合括号，前 N 能保留开头字段完整，
     * 对 LLM 解析比断裂的首尾更友好。插件单条记录放宽到 8000，避免业务数据被砍到残缺。
     */
    protected String truncate(String text, int maxLen) {
        if (text == null) return null;
        if (text.length() <= maxLen) return text;
        return text.substring(0, maxLen) + "...[truncated]";
    }
}
