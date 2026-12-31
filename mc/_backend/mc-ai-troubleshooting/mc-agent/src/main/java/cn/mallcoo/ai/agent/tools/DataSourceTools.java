package cn.mallcoo.ai.agent.tools;

import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import cn.mallcoo.ai.agent.model.CrossVerifyResult;
import cn.mallcoo.ai.agent.model.TroubleshootingContext;
import cn.mallcoo.ai.agent.session.AskUserBroker;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.tools.impl.ServerLogQueryTool;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import io.agentscope.core.agent.RuntimeContext;
import io.agentscope.core.tool.Tool;
import io.agentscope.core.tool.ToolParam;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;

import java.time.Duration;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.*;

/**
 * 向 AgentScope ReActAgent 注册的工具集（@Tool 方法）：
 *   1. ask_user           — 暂停推理，向运营提问
 *   2. query_data_sources — 并行查询多个数据源，LLM 决定查哪些，Java 并行执行
 *
 * 遵循 AgentScope 文档：
 *   - 不在 @Component 实例字段上存储请求级状态
 *   - @Tool 方法通过未标注 @ToolParam 的 RuntimeContext ctx 参数接收 per-call 上下文
 */
@Slf4j
@Component
public class DataSourceTools {

    // ---- 常量 ----
    /** 业务时区：本地时间串按上海时区转 Instant */
    private static final ZoneId SH_ZONE = ZoneId.of("Asia/Shanghai");
    private static final DateTimeFormatter LOCAL_DATE_TIME =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final String SOURCE_BIZ_LOG = "biz_log";
    private static final String SOURCE_TRACE = "trace";
    private static final String SOURCE_CENTRAL_LOG = "central_log";
    private static final String SOURCE_OPERATE_LOG = "operate_log";
    /** operate_log 允许的最大跨度（天） */
    private static final long OPERATE_LOG_MAX_DAYS = 90L;
    /** 标准日志（非 operate_log）下游硬限：2 小时 */
    private static final int NORMAL_MAX_HOURS = 2;
    /** 标准日志：用户给定时间窗口两端各扩展的分钟数 */
    private static final long TIME_PAD_MINUTES = 15L;
    /** 按时间窗口查询的插件：用户时间两端各扩展的分钟数（前后 30 分钟） */
    private static final long PLUGIN_TIME_PAD_MINUTES = 30L;
    private static final String SOURCE_PLUGIN = "plugin";
    /** 需强制用户给出故障时间的标准日志源（plugin / dify 除外） */
    private static final Set<String> STANDARD_LOG_SOURCES = Set.of(
            SOURCE_BIZ_LOG, SOURCE_TRACE, SOURCE_CENTRAL_LOG, SOURCE_OPERATE_LOG);
    /** plugin:<code> 源前缀 */
    private static final String PLUGIN_PREFIX = "plugin:";
    private static final String ERR_MISSING_MALL_ID =
            "{\"error\":\"missing_mallId\",\"message\":\"请先调用 ask_user 向运营确认商场 MallID\"}";
    private static final String ERR_MISSING_TIME =
            "{\"error\":\"missing_time\",\"message\":\"缺少用户提供的故障发生时间，禁止自行猜测；"
                    + "请先调用 ask_user 向运营确认后再查询\"}";

    private final ParallelQueryDispatcher dispatcher;
    private final ObjectMapper objectMapper;
    private final AskUserBroker askUserBroker;
    private final ServerLogQueryTool serverLogQueryTool;
    private final MpSessionResolver mpSessionResolver;
    private final BusinessPluginService businessPluginService;

    public DataSourceTools(ParallelQueryDispatcher dispatcher,
                           ObjectMapper objectMapper,
                           AskUserBroker askUserBroker,
                           ServerLogQueryTool serverLogQueryTool,
                           MpSessionResolver mpSessionResolver,
                           BusinessPluginService businessPluginService) {
        this.dispatcher = dispatcher;
        this.objectMapper = objectMapper;
        this.askUserBroker = askUserBroker;
        this.serverLogQueryTool = serverLogQueryTool;
        this.mpSessionResolver = mpSessionResolver;
        this.businessPluginService = businessPluginService;
    }

    // -----------------------------------------------------------------------
    // @Tool: query_data_sources — 并行查询多个数据源
    // -----------------------------------------------------------------------

    // 描述只保留机械契约（参数格式/结构）；sources 取值、sourceParams 结构示例、时间窗口系统行为、
    // 场景选择与调用策略统一由系统提示词（master_system_default + tools_guide_default，Mongo 可编辑）说明，
    // 避免编译期常量与运行时可编辑提示词双份维护产生冲突
    @Tool(
        name = "query_data_sources",
        description = "并行查询多个业务数据源（业务日志/链路/操作记录/专有插件）。\n" +
            "sources 取值范围、sourceParams 结构、时间窗口行为、场景选择策略均以系统提示词" +
            "（含「工具使用说明」「当前业务实际启用的标准数据源」「当前业务可用专有插件」各节）为准。"
    )
    public String queryDataSources(
            @ToolParam(name = "sources",
                       description = "数据源列表，如 [\"biz_log\",\"operate_log\"]")
            List<String> sources,
            @ToolParam(name = "businessTag",
                       description = "业务标识，如 coupon / park / crm / pay / user_center")
            String businessTag,
            @ToolParam(name = "mallId", required = false,
                       description = "商场/项目 ID（通常 10001～30000，现阶段常见 <20000）。"
                                     + "用户未写 MallID 时，可将对话中该区间的独立整数自动识别后传入，如 \"10553\"")
            String mallIdRaw,
            @ToolParam(name = "userId",    required = false, description = "用户ID（uid）") String userId,
            @ToolParam(name = "mobile",    required = false, description = "用户手机号") String mobile,
            @ToolParam(name = "plateNo",   required = false,
                       description = "车牌号。停车缴费/出场类问题必填；支持无会员仅凭车牌排查，此时不必传 userId/mobile") String plateNo,
            @ToolParam(name = "tableName", required = false,
                       description = "操作日志(operate_log)记录级标识：表名，与 bzRefID 二选一必填；仅查 operate_log 时使用") String tableName,
            @ToolParam(name = "bzRefID",   required = false,
                       description = "操作日志(operate_log)记录级标识：记录ID，与 tableName 二选一必填；仅查 operate_log 时使用") String bzRefID,
            @ToolParam(name = "timeStart", required = false,
                       description = "查询起始时间，格式 YYYY-MM-DD HH:mm:ss（上海时区，空格分隔）；"
                                     + "查标准日志时必须与 timeEnd 同时传入") String timeStart,
            @ToolParam(name = "timeEnd",   required = false,
                       description = "查询结束时间，格式 YYYY-MM-DD HH:mm:ss（上海时区，空格分隔）；"
                                     + "查标准日志时必须与 timeStart 同时传入") String timeEnd,
            @ToolParam(name = "sourceParams", required = false,
                       description = "按源隔离的专属参数（JSON 对象），结构 {\"<source>\":{...}}；"
                                     + "key 为 source 名或 plugin:<pluginCode>，取值与示例见系统提示词「工具使用说明」节")
            Object sourceParamsRaw,
            RuntimeContext ctx) {

        TroubleshootingContext tc = ctx != null ? ctx.get(TroubleshootingContext.class) : null;

        if (sources == null || sources.isEmpty()) {
            return "{\"error\":\"sources 列表不能为空\"}";
        }

        // MallID 必须从对话经工具入参传入，不用登录会话 mallId
        OptionalLong mallIdOpt = parseMallId(mallIdRaw);
        if (mallIdOpt.isEmpty()) {
            return ERR_MISSING_MALL_ID;
        }
        long mallId = mallIdOpt.getAsLong();

        Instant startOrNull = parseInstantOrNull(timeStart);
        Instant endOrNull = parseInstantOrNull(timeEnd);
        // 标准日志源强制同时给出可解析的 timeStart + timeEnd；仅 dify / 无时间窗口插件可不传
        if (requiresUserTime(sources) && (startOrNull == null || endOrNull == null)) {
            return ERR_MISSING_TIME;
        }
        // 按时间窗口查询的插件同样强制时间：兜底默认窗口曾导致停车记录查历史订单返回空的线上问题
        if (startOrNull == null || endOrNull == null) {
            String err = checkTimeWindowPlugins(sources);
            if (err != null) return err;
        }
        // 无用户时间时不再兜底「最近 2 小时」：时间置 null 透传。
        // 需要时间的源在上方已被强制拦截；剩余可达此处的只有 dify / 无时间窗口插件，时间对其无意义，
        // 工具层（AbstractFunctionTool/PluginCallTool）对 null 各有防御，审计里也不再出现凭空捏造的窗口
        // 标准日志 ±15 分钟；插件 ±30 分钟（用户区间两端各扩）
        Optional<Instant[]> paddedStd = resolvePaddedWindow(startOrNull, endOrNull, TIME_PAD_MINUTES);
        Optional<Instant[]> paddedPlugin = resolvePaddedWindow(startOrNull, endOrNull, PLUGIN_TIME_PAD_MINUTES);
        final Instant stdStart = paddedStd.map(w -> w[0]).orElse(null);
        final Instant stdEnd = paddedStd.map(w -> w[1]).orElse(null);
        final Instant pluginStart = paddedPlugin.map(w -> w[0]).orElse(null);
        final Instant pluginEnd = paddedPlugin.map(w -> w[1]).orElse(null);

        // 解析 sourceParams：LLM 可能直接传 JSON 对象（AgentScope 映射为 Map）或 JSON 字符串
        Map<String, Object> resolvedSourceParams = null;
        if (sourceParamsRaw instanceof Map) {
            @SuppressWarnings("unchecked")
            Map<String, Object> m = (Map<String, Object>) sourceParamsRaw;
            resolvedSourceParams = m;
        } else if (sourceParamsRaw instanceof String s && !s.isBlank()) {
            try {
                resolvedSourceParams = objectMapper.readValue(s, new TypeReference<>() {});
            } catch (Exception e) {
                log.debug("Cannot parse sourceParams JSON: {}", s);
            }
        }
        final Map<String, Object> finalSourceParams = resolvedSourceParams;

        // 构建 QuerySpec：plugin:xxx 拆为 source=plugin + pluginCode；时间按 source 扩窗/收束
        List<ParallelQueryDispatcher.QuerySpec> specs = sources.stream()
                .filter(s -> s != null && !s.isBlank())
                .map(source -> {
                    source = source.trim();
                    String pluginCode = null;
                    String resolvedSource = source;
                    if (source.startsWith(PLUGIN_PREFIX)) {
                        pluginCode = source.substring(PLUGIN_PREFIX.length());
                        resolvedSource = SOURCE_PLUGIN;
                    }
                    String paramKey = SOURCE_PLUGIN.equals(resolvedSource) ? source : resolvedSource;
                    Map<String, Object> perSource = extractPerSource(finalSourceParams, paramKey);
                    Instant winStart;
                    Instant winEnd;
                    if (SOURCE_PLUGIN.equals(resolvedSource)) {
                        winStart = pluginStart;
                        winEnd = pluginEnd;
                    } else {
                        winEnd = stdEnd;
                        winStart = clampStart(resolvedSource, stdStart, stdEnd);
                    }
                    return new ParallelQueryDispatcher.QuerySpec(
                            resolvedSource, businessTag, pluginCode,
                            userId, mobile, plateNo, tableName, bzRefID,
                            winStart, winEnd,
                            perSource);
                })
                .toList();

        if (tc != null) {
            List<Map<String, String>> planSources = specs.stream().map(s -> {
                Map<String, String> m = new LinkedHashMap<>();
                m.put("source", s.source());
                m.put("businessTag", s.businessTag() != null ? s.businessTag() : "");
                return m;
            }).toList();
            tc.emitSafe(TroubleshootingEvent.plan(planSources));
        }

        String sessionId = tc != null ? tc.getSessionId() : null;
        String channelId = tc != null ? tc.getChannelId() : null;
        String requestId = tc != null ? tc.getRequestId() : null;
        String mpSession = mpSessionResolver.resolve(tc != null ? tc.getMpSession() : null);
        String operatorId   = tc != null ? tc.getOperatorId()   : null;
        String operatorName = tc != null ? tc.getOperatorName() : null;

        List<ParallelQueryDispatcher.QueryResult> results = dispatcher.dispatch(
                specs, sessionId, channelId, requestId, mpSession, mallId, operatorId, operatorName, tc);

        if (tc != null) {
            results.stream().filter(ParallelQueryDispatcher.QueryResult::hasData)
                    .forEach(r -> tc.incrementSuccessfulDataSourceCount());
            CrossVerifyResult cv = dispatcher.crossVerify(results);
            tc.setCrossVerifyResult(cv);
            if (cv.conflicts() != null && !cv.conflicts().isEmpty()) {
                tc.emitSafe(TroubleshootingEvent.conflicts(cv.conflicts()));
            }
        }

        try {
            List<Map<String, Object>> output = results.stream().map(r -> {
                Map<String, Object> m = new LinkedHashMap<>();
                m.put("source", r.source());
                m.put("businessTag", r.businessTag());
                m.put("statusCode", r.statusCode());
                m.put("summary", r.summary());
                m.put("anomalies", r.anomalies());
                return m;
            }).toList();
            Map<String, Object> resp = new LinkedHashMap<>();
            resp.put("results", output);
            if (tc != null && tc.getCrossVerifyResult() != null) {
                CrossVerifyResult cv = tc.getCrossVerifyResult();
                Map<String, Object> cvm = new LinkedHashMap<>();
                cvm.put("corroboratingSources", cv.corroboratingSources());
                cvm.put("hasTraceIdLink", cv.hasTraceIdLink());
                cvm.put("linkedTraceIds", cv.linkedTraceIds());
                cvm.put("conflicts", cv.conflicts());
                resp.put("crossVerify", cvm);
            }
            return objectMapper.writeValueAsString(resp);
        } catch (Exception e) {
            log.error("Failed to serialize dispatch results: {}", e.getMessage(), e);
            return "{\"error\":\"结果序列化失败\"}";
        }
    }

    // -----------------------------------------------------------------------
    // @Tool: check_server_health — 全局 SaaS 系统健康状态
    // -----------------------------------------------------------------------

    @Tool(
        name = "check_server_health",
        description = "查询整个 SaaS 系统所有组件的当前健康状态，与具体业务无关。\n" +
            "仅在用户反映系统整体不可用、或疑似基础设施/服务器层故障时调用。\n" +
            "无需任何参数，直接调用即可。"
    )
    public String checkServerHealth(RuntimeContext ctx) {
        TroubleshootingContext tc = ctx != null ? ctx.get(TroubleshootingContext.class) : null;
        if (tc != null) tc.emitSafe(TroubleshootingEvent.subAgentRunning("server_health", "system"));

        ToolRequest req = ToolRequest.builder()
                .sessionId(tc != null ? tc.getSessionId() : null)
                .channelId(tc != null ? tc.getChannelId() : null)
                .requestId(tc != null ? tc.getRequestId() : null)
                .mpSession(mpSessionResolver.resolve(tc != null ? tc.getMpSession() : null))
                .mallId(tc != null ? tc.getMallId() : null)
                .operatorId(tc != null ? tc.getOperatorId() : null)
                .operatorName(tc != null ? tc.getOperatorName() : null)
                .businessTag("system")
                .build();

        ToolResult result = serverLogQueryTool.execute(req);
        if (tc != null) tc.emitSafe(TroubleshootingEvent.subAgentComplete(
                "server_health", result.getStatusCode(),
                result.getEntries() != null && !result.getEntries().isEmpty()
                        ? result.getEntries().get(0).getDesc() : result.getStatusCode()));

        try {
            return objectMapper.writeValueAsString(result.getEntries());
        } catch (Exception e) {
            return "{\"error\":\"序列化失败\"}";
        }
    }

    // -----------------------------------------------------------------------
    // @Tool: ask_user — 暂停推理，向运营提问
    // -----------------------------------------------------------------------

    @Tool(
        name = "ask_user",
        description = "向运营提问，获取排障真正缺失的必要信息（如 MallID、故障时间、车牌等）。\n" +
            "仅当无法从已有信息推断，且该信息是继续排障的必要条件时调用。\n" +
            "停车缴费支持无会员：已有车牌时不要再强要手机号/用户ID。\n" +
            "将所有缺失参数合并为一个问题一次性提问，不要多次调用。"
    )
    public String askUser(
            @ToolParam(name = "question", description = "向运营的提问内容") String question,
            @ToolParam(name = "inputType", required = false,
                       description = "输入类型：text（默认）/ number / select") String inputType,
            RuntimeContext ctx) {

        TroubleshootingContext tc = ctx != null ? ctx.get(TroubleshootingContext.class) : null;
        String taskId = tc != null ? tc.getTaskId() : null;

        if (taskId == null) {
            log.warn("ask_user called without taskId in context");
            return "{\"error\":\"no taskId in context\"}";
        }

        if (tc != null) {
            tc.emitSafe(TroubleshootingEvent.askUser(question, inputType));
        }

        String answer = askUserBroker.waitForAnswer(taskId);
        if (AskUserBroker.CANCEL_SENTINEL.equals(answer)) {
            return "{\"cancelled\":true,\"message\":\"用户已停止生成\"}";
        }
        return answer != null ? answer : "";
    }

    // -----------------------------------------------------------------------
    // 工具方法
    // -----------------------------------------------------------------------

    /**
     * 检查 sources 中按时间窗口查询的插件（requestTemplate/url 引用 ${startTime}/${endTime}）。
     * 存在此类插件且未传时间 → 返回 missing_time 错误 JSON，逼 LLM 给出覆盖目标日期的窗口
     * 或调用 ask_user 确认；不存在 → 返回 null 放行。
     */
    private String checkTimeWindowPlugins(List<String> sources) {
        List<String> timePlugins = sources.stream()
                .filter(Objects::nonNull)
                .map(String::trim)
                .filter(s -> s.startsWith(PLUGIN_PREFIX))
                .map(s -> s.substring(PLUGIN_PREFIX.length()))
                .filter(code -> businessPluginService.getPlugin(code)
                        .map(BusinessPlugin::usesTimeWindow).orElse(false))
                .toList();
        if (timePlugins.isEmpty()) return null;
        return "{\"error\":\"missing_time\",\"message\":\"插件 " + String.join("、", timePlugins)
                + " 按时间窗口查询，必须使用用户提供的时间（禁止自行猜测）；"
                + "请先调用 ask_user 向运营确认故障发生时间，再以顶层 timeStart/timeEnd 传入"
                + "（系统会在用户窗口两端各再扩展 30 分钟）\"}";
    }

    /** sources 是否包含需强制时间的标准日志源（plugin:/dify 不算） */
    static boolean requiresUserTime(List<String> sources) {
        if (sources == null) return false;
        return sources.stream()
                .filter(Objects::nonNull)
                .map(String::trim)
                .anyMatch(STANDARD_LOG_SOURCES::contains);
    }

    /** 解析商场 ID；空/非数字返回 empty */
    static OptionalLong parseMallId(String mallIdRaw) {
        if (mallIdRaw == null || mallIdRaw.isBlank()) return OptionalLong.empty();
        try {
            return OptionalLong.of(Long.parseLong(mallIdRaw.trim()));
        } catch (NumberFormatException e) {
            return OptionalLong.empty();
        }
    }

    /**
     * 解析时间串为 Instant；失败或空白返回 null（不用默认值）。
     * 支持：YYYY-MM-DD HH:mm:ss（上海时区）、ISO_LOCAL_DATE_TIME、Instant ISO-8601。
     */
    static Instant parseInstantOrNull(String value) {
        if (value == null || value.isBlank()) return null;
        String v = value.trim();
        try {
            return Instant.parse(v);
        } catch (DateTimeParseException ignored) {
            // fall through
        }
        try {
            return LocalDateTime.parse(v, LOCAL_DATE_TIME).atZone(SH_ZONE).toInstant();
        } catch (DateTimeParseException ignored) {
            // fall through
        }
        try {
            return LocalDateTime.parse(v, DateTimeFormatter.ISO_LOCAL_DATE_TIME)
                    .atZone(SH_ZONE).toInstant();
        } catch (DateTimeParseException e) {
            log.debug("Cannot parse timeStart/End '{}'", value);
            return null;
        }
    }

    /**
     * 单端补全后两端各扩 padMinutes。
     * 两侧皆 null → empty；仅一侧有值 → 以该时刻为起止再扩窗。
     */
    static Optional<Instant[]> resolvePaddedWindow(Instant start, Instant end) {
        return resolvePaddedWindow(start, end, TIME_PAD_MINUTES);
    }

    /**
     * 单端补全后两端各扩指定分钟数。
     * 两侧皆 null → empty；仅一侧有值 → 以该时刻为起止再扩窗。
     */
    static Optional<Instant[]> resolvePaddedWindow(Instant start, Instant end, long padMinutes) {
        if (start == null && end == null) return Optional.empty();
        Instant s = start != null ? start : end;
        Instant e = end != null ? end : start;
        if (e.isBefore(s)) {
            Instant tmp = s;
            s = e;
            e = tmp;
        }
        return Optional.of(new Instant[]{
                s.minus(Duration.ofMinutes(padMinutes)),
                e.plus(Duration.ofMinutes(padMinutes))
        });
    }

    /**
     * 从 sourceParams 中取出指定 source 的专属参数（扁平 Map）。
     * 外层 value 应为 JSON 对象（Map），非 Map 时忽略（防御性，LLM 传错结构不致 NPE）。
     */
    @SuppressWarnings("unchecked")
    private static Map<String, Object> extractPerSource(Map<String, Object> sourceParams, String paramKey) {
        if (sourceParams == null || paramKey == null) return null;
        Object v = sourceParams.get(paramKey);
        return v instanceof Map ? (Map<String, Object>) v : null;
    }

    /**
     * 扩窗后的安全上限（废除 trace 整天、biz_log 15 分钟锚）：
     * operate_log → 90 天；其余标准日志 → 2h；plugin/dify 不收束。
     * start/end 为 null（无用户时间，仅 dify/无时间窗口插件可达）时原样返回，不做收束。
     */
    static Instant clampStart(String source, Instant start, Instant end) {
        if (start == null || end == null) return start;
        if (SOURCE_OPERATE_LOG.equals(source)) {
            return Duration.between(start, end).toDays() > OPERATE_LOG_MAX_DAYS
                    ? end.minus(Duration.ofDays(OPERATE_LOG_MAX_DAYS))
                    : start;
        }
        if (STANDARD_LOG_SOURCES.contains(source)) {
            return Duration.between(start, end).toHours() >= NORMAL_MAX_HOURS
                    ? end.minus(Duration.ofHours(NORMAL_MAX_HOURS))
                    : start;
        }
        return start;
    }
}
