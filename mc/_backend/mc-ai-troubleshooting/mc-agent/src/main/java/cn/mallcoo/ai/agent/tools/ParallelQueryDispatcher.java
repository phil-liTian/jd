package cn.mallcoo.ai.agent.tools;

import cn.mallcoo.ai.agent.master.TroubleshootingEvent;
import cn.mallcoo.ai.agent.model.AgentObservation;
import cn.mallcoo.ai.agent.model.CrossVerifyResult;
import cn.mallcoo.ai.agent.model.TroubleshootingContext;
import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.config.service.SystemSettingService;
import cn.mallcoo.ai.tools.base.AbstractFunctionTool;
import cn.mallcoo.ai.tools.impl.*;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import com.fasterxml.jackson.databind.ObjectMapper;
import io.agentscope.core.message.Msg;
import io.agentscope.core.message.MsgRole;
import io.agentscope.core.model.ChatResponse;
import io.agentscope.core.model.GenerateOptions;
import io.agentscope.core.model.Model;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.TimeUnit;

/**
 * 并行查询调度器。
 * 接受多个 QuerySpec，并行执行对应工具调用，向 sink 推送单个子查询的进度事件。
 * LLM 数据清洗逻辑从 DataSourceTools 迁移到此类统一管理。
 */
@Slf4j
@Component
public class ParallelQueryDispatcher {

    /** no_data 回显实际查询窗口用：上海时区本地时间 */
    private static final DateTimeFormatter WINDOW_FMT = DateTimeFormatter
            .ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(ZoneId.of("Asia/Shanghai"));

    @Autowired private BizLogQueryTool bizLogQueryTool;
    @Autowired private TraceSearchTool traceSearchTool;
    @Autowired private OperateLogQueryTool operateLogQueryTool;
    @Autowired private CentralLogQueryTool centralLogQueryTool;
    @Autowired private PluginCallTool pluginCallTool;
    @Autowired private BusinessPluginService pluginService;
    @Autowired private BusinessConfigService businessConfigService;
    @Autowired private SystemSettingService systemSettingService;
    @Autowired private Model chatModel;
    @Autowired private ObjectMapper objectMapper;

    /** 单个子查询的描述 */
    public record QuerySpec(
            String source,        // biz_log | trace | operate_log | central_log | dify | plugin
            String businessTag,
            String pluginCode,    // source=plugin 时使用
            String userId,
            String mobile,
            String plateNo,       // 车牌号（停车场景，biz_log 非必填）
            String tableName,     // 操作日志(operate_log)记录级标识，与 bzRefID 二选一
            String bzRefID,       // 操作日志(operate_log)记录级标识，与 tableName 二选一
            Instant timeWindowStart,
            Instant timeWindowEnd,
            Map<String, Object> sourceParams  // 该 source 的专属参数（LLM 经 sourceParams 传入，按源拆分）
    ) {}

    /** 单个子查询的执行结果 */
    public record QueryResult(
            String source,
            String pluginCode,    // source=plugin 时的插件编码，用于交叉验证区分不同插件
            String businessTag,
            String statusCode,
            String summary,
            List<AgentObservation.AnomalyItem> anomalies,
            boolean hasData        // true 时计入 successfulDataSourceCount
    ) {}

    /**
     * 并行派发所有查询。
     * 每个子查询开始/完成时向 TroubleshootingContext.sink 推送进度事件。
     * 整体超时从系统设置（queryTimeoutSec）读取；超时的子查询以 error 状态返回，不影响其他子查询。
     *
     * @param queries 查询列表
     * @param tc      per-call 排障上下文（可为 null，则不推送进度事件）
     */
    public List<QueryResult> dispatch(
            List<QuerySpec> queries,
            String sessionId, String channelId, String requestId,
            String mpSession, Long sessionMallId,
            String operatorId, String operatorName,
            TroubleshootingContext tc) {

        if (queries == null || queries.isEmpty()) return List.of();

        // 单次 dispatch 内超时秒数从系统设置读取（运行时改 Mongo 即生效），缓存到局部变量避免多次读 Mongo
        int timeoutSec = systemSettingService.get().getQueryTimeoutSec();

        List<CompletableFuture<QueryResult>> futures = queries.stream().map(q ->
                CompletableFuture.supplyAsync(() -> {
                    String label = specLabel(q);
                    if (tc != null) tc.emitSafe(TroubleshootingEvent.subAgentRunning(label, q.businessTag()));
                    QueryResult r = executeOne(q, sessionId, channelId, requestId, mpSession, sessionMallId, operatorId, operatorName);
                    if (tc != null) tc.emitSafe(TroubleshootingEvent.subAgentComplete(
                            label, r.statusCode(), r.summary()));
                    return r;
                }).exceptionally(e -> {
                    log.error("Sub-query failed source={} tag={}: {}", q.source(), q.businessTag(), e.getMessage(), e);
                    String errMsg = e.getMessage();
                    String label = specLabel(q);
                    if (tc != null) tc.emitSafe(TroubleshootingEvent.subAgentComplete(label, "error", errMsg));
                    return new QueryResult(q.source(), q.pluginCode(), q.businessTag(), "error", errMsg, List.of(), false);
                })
        ).toList();

        try {
            CompletableFuture.allOf(futures.toArray(new CompletableFuture[0]))
                    .get(timeoutSec, TimeUnit.SECONDS);
        } catch (Exception e) {
            log.warn("Dispatch partial timeout after {}s: {}", timeoutSec, e.getMessage());
        }

        return futures.stream()
                .map(f -> f.getNow(null))
                .filter(Objects::nonNull)
                .toList();
    }

    private QueryResult executeOne(QuerySpec q,
                                    String sessionId, String channelId, String requestId,
                                    String mpSession, Long sessionMallId,
                                    String operatorId, String operatorName) {
        // 数据源门控：业务未启用对应标准插件时直接拦截，不发起 HTTP 调用
        String blocked = checkEnabled(q.source(), q.businessTag());
        if (blocked != null) {
            return new QueryResult(q.source(), q.pluginCode(), q.businessTag(), "blocked", blocked, List.of(), false);
        }
        AbstractFunctionTool tool = resolveTool(q);
        if (tool == null) {
            return new QueryResult(q.source(), q.pluginCode(), q.businessTag(), "blocked",
                    "未知数据源: " + q.source(), List.of(), false);
        }

        ToolRequest request = buildRequest(q, sessionId, channelId, requestId, mpSession, sessionMallId, operatorId, operatorName);
        ToolResult result = tool.execute(request);
        return toQueryResult(q, result);
    }

    /** 数据源门控：返回 null 表示放行，返回非 null 为拦截原因 */
    private String checkEnabled(String source, String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return "未指定 businessTag";
        return switch (source) {
            case "biz_log" -> bizLogEnabled(businessTag)
                    ? null : "该业务未启用业务日志";
            case "trace" -> traceEnabled(businessTag)
                    ? null : "该业务未启用链路追踪";
            case "central_log" -> centralLogEnabled(businessTag)
                    ? null : "该业务未启用集中式日志";
            case "operate_log" -> operateLogEnabled(businessTag)
                    ? null : "该业务未启用操作日志";
            default -> null; // dify / plugin 不做业务级门控
        };
    }

    /** 业务是否启用业务日志标准插件（bizLogConfig.enabled=true）；null 视为未启用 */
    private boolean bizLogEnabled(String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return false;
        return businessConfigService.getByCode(businessTag)
                .map(c -> c.getBizLogConfig() != null && Boolean.TRUE.equals(c.getBizLogConfig().getEnabled()))
                .orElse(false);
    }

    /** 业务是否启用链路追踪标准插件；traceConfig 为 null 或 enabled!=true 时未启用（默认关闭） */
    private boolean traceEnabled(String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return false;
        return businessConfigService.getByCode(businessTag)
                .map(c -> c.getTraceConfig() != null
                        && Boolean.TRUE.equals(c.getTraceConfig().getEnabled()))
                .orElse(false);
    }

    /** 业务是否启用集中式日志（ELK）标准插件；centralLogConfig 为 null 或 enabled!=true 时未启用（默认关闭） */
    private boolean centralLogEnabled(String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return false;
        return businessConfigService.getByCode(businessTag)
                .map(c -> c.getCentralLogConfig() != null
                        && Boolean.TRUE.equals(c.getCentralLogConfig().getEnabled()))
                .orElse(false);
    }

    /** 业务是否启用操作日志标准插件；operateLogConfig 为 null 或 enabled!=true 时未启用（默认关闭） */
    private boolean operateLogEnabled(String businessTag) {
        if (businessTag == null || businessTag.isBlank()) return false;
        return businessConfigService.getByCode(businessTag)
                .map(c -> c.getOperateLogConfig() != null
                        && Boolean.TRUE.equals(c.getOperateLogConfig().getEnabled()))
                .orElse(false);
    }

    private AbstractFunctionTool resolveTool(QuerySpec q) {
        return switch (q.source()) {
            case "biz_log" -> bizLogQueryTool;
            case "trace" -> traceSearchTool;
            case "operate_log" -> operateLogQueryTool;
            case "central_log" -> centralLogQueryTool;
            // dify 未接通：DifyDocQueryTool 不继承 AbstractFunctionTool（签名 search(datasetId,query,...)），
            // 且检索词来源与 difyDatasetId 配置尚未打通，暂走 default → "未知数据源"
            case "plugin" -> pluginCallTool;
            default -> null;
        };
    }

    private ToolRequest buildRequest(QuerySpec q,
                                      String sessionId, String channelId, String requestId,
                                      String mpSession, Long sessionMallId,
                                      String operatorId, String operatorName) {
        // mallId 由 DataSourceTools 从对话工具入参解析后传入，不再使用登录会话 mallId
        Long resolvedMallId = sessionMallId;

        // systemIds 从 BusinessConfig.traceConfig.services 提取 systemId 列表
        List<String> serviceNames = List.of();
        if (q.businessTag() != null && !q.businessTag().isBlank()) {
            serviceNames = businessConfigService.getByCode(q.businessTag())
                    .map(c -> {
                        if (c.getTraceConfig() == null || c.getTraceConfig().getServices() == null)
                            return List.<String>of();
                        return c.getTraceConfig().getServices().stream()
                                .map(s -> s.getSystemId())
                                .filter(id -> id != null && !id.isBlank())
                                .toList();
                    })
                    .orElse(List.of());
        }

        // appNames 从 BusinessConfig.centralLogConfig.services 提取 appName 列表
        List<String> appNames = List.of();
        if (q.businessTag() != null && !q.businessTag().isBlank()) {
            appNames = businessConfigService.getByCode(q.businessTag())
                    .map(c -> {
                        if (c.getCentralLogConfig() == null || c.getCentralLogConfig().getServices() == null)
                            return List.<String>of();
                        return c.getCentralLogConfig().getServices().stream()
                                .map(s -> s.getAppName())
                                .filter(name -> name != null && !name.isBlank())
                                .toList();
                    })
                    .orElse(List.of());
        }

        Map<String, Object> extraFilters = new HashMap<>();

        // 操作日志记录级标识：tableName / bzRefID 二选一，透传给 OperateLogQueryTool
        if (q.tableName() != null && !q.tableName().isBlank()) extraFilters.put("tableName", q.tableName());
        if (q.bzRefID() != null && !q.bzRefID().isBlank()) extraFilters.put("bzRefID", q.bzRefID());

        // 插件工具：注入 plugin + pluginCode 到 extraFilters（dispatcher 注入的非 LLM 参数）；
        // 插件的 LLM 动态参数走 sourceParams（统一通道），不再放 extraFilters
        if ("plugin".equals(q.source()) && q.pluginCode() != null) {
            pluginService.getPlugin(q.pluginCode()).ifPresent(plugin -> {
                extraFilters.put("plugin", plugin);
                extraFilters.put("pluginCode", q.pluginCode());
            });
        }

        return ToolRequest.builder()
                .sessionId(sessionId).channelId(channelId).requestId(requestId)
                .businessTag(q.businessTag())
                .serviceNames(serviceNames)
                .appNames(appNames)
                .userId(q.userId()).mobile(q.mobile()).plateNo(q.plateNo())
                .mallId(resolvedMallId)
                .operatorId(operatorId).operatorName(operatorName)
                .mpSession(mpSession)
                .extraFilters(extraFilters.isEmpty() ? null : extraFilters)
                .sourceParams(q.sourceParams())
                // 不做任何默认时间兜底：需要时间的工具在 DataSourceTools 已强制拦截，
                // 时间为 null 时原样透传，工具层各自防御（标准工具 blocked / 插件工具 usesTimeWindow 拦截）
                .timeWindowStart(q.timeWindowStart())
                .timeWindowEnd(q.timeWindowEnd())
                .build();
    }

    private QueryResult toQueryResult(QuerySpec q, ToolResult result) {
        String source = q.source();
        String tag = q.businessTag();
        String code = result.getStatusCode() != null ? result.getStatusCode() : "no_data";

        // 非成功或无数据：只给大模型状态级 summary，不把接口报错 message 喂给大模型分析；
        // 具体错误信息已由工具写入 rawError/rawResponse，落审计日志供人工回溯
        if (!"success".equals(code) || result.getEntries() == null || result.getEntries().isEmpty()) {
            String summary = switch (code) {
                case "blocked", "circuit_open" -> result.getBlockReason() != null
                        ? result.getBlockReason() : "工具被拦截: " + code;
                // no_data 必须回显实际查询窗口：LLM 才能发现窗口不覆盖目标事件日期并带正确时间重试
                case "no_data" -> (result.getBlockReason() != null
                        ? result.getBlockReason() : "该时间段未找到数据")
                        + timeWindowHint(q);
                case "timeout" -> "接口调用超时";
                case "error" -> "接口调用失败，已记录详情";
                default -> "工具返回: " + code;
            };
            return new QueryResult(source, q.pluginCode(), tag, code, summary, List.of(), false);
        }

        // 有数据：走 LLM 清洗
        String agentName = source.toUpperCase() + "Agent";
        String cleaned = llmClean(agentName, tag, result);

        // 解析 anomalies
        List<AgentObservation.AnomalyItem> anomalies = List.of();
        String summary = "已获取 " + result.getEntries().size() + " 条记录";
        try {
            var node = objectMapper.readTree(cleaned);
            if (node.has("anomalies")) {
                anomalies = objectMapper.convertValue(node.get("anomalies"),
                        objectMapper.getTypeFactory().constructCollectionType(
                                List.class, AgentObservation.AnomalyItem.class));
            }
            if (node.has("summary") && !node.get("summary").asText().isBlank()) {
                summary = node.get("summary").asText();
            }
        } catch (Exception e) {
            log.debug("Failed to parse LLM clean result: {}", e.getMessage());
        }

        // 用户中心插件：把「本人用户ID」钉进 summary/anomalies，避免清洗模型丢掉字段 ID
        String memberHint = extractMemberIdentityHint(result);
        if (memberHint != null) {
            if (summary == null || !summary.contains("本人用户ID")) {
                summary = memberHint + (summary == null || summary.isBlank() ? "" : " | " + summary);
            }
            anomalies = prependIdentityAnomaly(anomalies, memberHint);
        }

        return new QueryResult(source, q.pluginCode(), tag, "success", summary, anomalies, true);
    }

    /** 从插件 entries 提取 PluginCallTool 注入的【会员身份】行 */
    private static String extractMemberIdentityHint(ToolResult result) {
        if (result.getEntries() == null) return null;
        for (ToolResult.LogEntry e : result.getEntries()) {
            if (e.getDesc() == null) continue;
            int start = e.getDesc().indexOf("【会员身份】");
            if (start < 0) continue;
            String rest = e.getDesc().substring(start);
            int end = rest.indexOf('\n');
            String line = (end >= 0 ? rest.substring(0, end) : rest).trim();
            return line.isBlank() ? null : line;
        }
        return null;
    }

    private static List<AgentObservation.AnomalyItem> prependIdentityAnomaly(
            List<AgentObservation.AnomalyItem> anomalies, String memberHint) {
        List<AgentObservation.AnomalyItem> list = new ArrayList<>();
        list.add(AgentObservation.AnomalyItem.builder()
                .level("INFO").service("plugin").desc(memberHint).suspect(false).build());
        if (anomalies != null) {
            for (AgentObservation.AnomalyItem a : anomalies) {
                if (a != null && a.getDesc() != null && a.getDesc().contains("本人用户ID")) {
                    continue; // 避免与清洗结果重复
                }
                list.add(a);
            }
        }
        return list;
    }

    /**
     * 多数据源交叉验证：
     * - 冲突检测：有数据源 vs 失败源（含 blocked/no_data/error/timeout，仅排除 circuit_open）→ 结果不一致
     * - 跨源 traceId 关联：同 traceId 出现在 ≥2 源 → 强佐证（链路可串联）
     * - 佐证源数：有有效数据的源数量（≥2 为多源佐证）
     */
    public CrossVerifyResult crossVerify(List<QueryResult> results) {
        if (results == null || results.isEmpty()) {
            return new CrossVerifyResult(List.of(), 0, false, List.of());
        }
        List<String> withData = new ArrayList<>();
        List<String> failed = new ArrayList<>();
        Map<String, Set<String>> traceSources = new HashMap<>();
        for (QueryResult r : results) {
            String label = sourceLabel(r);
            if (r.hasData()) {
                withData.add(label);
            } else if (!"circuit_open".equals(r.statusCode())) {
                // blocked/no_data/error/timeout 均纳入冲突检测：
                // 业务未启用(blocked)或查无数据(no_data)都应让 LLM 在结论里显式说明差异
                failed.add(label + "(" + r.statusCode() + ")");
            }
            if (r.anomalies() != null) {
                for (AgentObservation.AnomalyItem a : r.anomalies()) {
                    if (a.getTraceId() != null && !a.getTraceId().isBlank()) {
                        traceSources.computeIfAbsent(a.getTraceId(), k -> new HashSet<>()).add(label);
                    }
                }
            }
        }
        List<String> conflicts = new ArrayList<>();
        if (!withData.isEmpty() && !failed.isEmpty()) {
            conflicts.add("数据源结果不一致：有数据[" + String.join(",", withData)
                    + "] vs 失败[" + String.join(",", failed) + "]");
        }
        List<String> linked = traceSources.entrySet().stream()
                .filter(e -> e.getValue().size() >= 2)
                .map(Map.Entry::getKey)
                .toList();
        return new CrossVerifyResult(conflicts, withData.size(), !linked.isEmpty(), linked);
    }

    /**
     * 生成实际查询窗口提示，附加在 no_data summary 后。
     * LLM 看到实际窗口后可自行判断目标事件是否落在窗口外，并带覆盖目标日期的 timeStart/timeEnd 重试。
     */
    private static String timeWindowHint(QuerySpec q) {
        if (q.timeWindowStart() == null || q.timeWindowEnd() == null) return "";
        return "（实际查询窗口 " + WINDOW_FMT.format(q.timeWindowStart())
                + " ~ " + WINDOW_FMT.format(q.timeWindowEnd())
                + "，若目标事件不在该窗口内，请传入覆盖目标日期的 timeStart/timeEnd 重试）";
    }

    /**
     * 数据源展示标签：plugin 用 "plugin:<pluginCode>" 区分不同插件，其余 source 直接用原名。
     * 交叉验证、事件推送、结果序列化均用此标签，避免多个插件都被显示为 "plugin" 无法区分。
     */
    public static String sourceLabel(QueryResult r) {
        if ("plugin".equals(r.source())
                && r.pluginCode() != null && !r.pluginCode().isBlank()) {
            return "plugin:" + r.pluginCode();
        }
        return r.source();
    }

    /** QuerySpec 版标签，用于事件推送（QueryResult 尚未生成时） */
    public static String specLabel(QuerySpec q) {
        if ("plugin".equals(q.source())
                && q.pluginCode() != null && !q.pluginCode().isBlank()) {
            return "plugin:" + q.pluginCode();
        }
        return q.source();
    }

    // -----------------------------------------------------------------------
    // LLM 数据清洗（从 DataSourceTools 迁移）
    // -----------------------------------------------------------------------

    String llmClean(String agentName, String businessTag, ToolResult toolResult) {
        try {
            // 只送关键字段给 LLM（去掉 rawSnippet 避免重复），并截断总长度防止 token 超限。
            // 上限 30000：单条 desc 已在工具层放宽（日志 1200 / 插件 8000），这里收束总量，
            // 约 3-5 条插件记录或数十条日志，足够 LLM 提取异常且不超 context window。
            String rawData = objectMapper.writeValueAsString(toolResult.getEntries().stream()
                    .map(e -> {
                        java.util.Map<String, Object> m = new java.util.LinkedHashMap<>();
                        m.put("level", e.getLevel());
                        m.put("time", e.getTime());
                        m.put("service", e.getService());
                        m.put("desc", e.getDesc());
                        return m;
                    })
                    .toList());
            if (rawData.length() > 30000) rawData = rawData.substring(0, 30000) + "...[truncated]";
            String prompt = "你是数据清洗助手。请将以下原始日志/业务数据提取为结构化的异常观测结果。\n" +
                    "【重要】保留所有有诊断价值的条目，不要过度合并：\n" +
                    "- ERROR/WARN 级别必须全部保留\n" +
                    "- 关键 INFO（含状态码、金额、时间、ID、错误描述等业务字段）也需保留，作为异常上下文\n" +
                    "- 同类条目只有在内容高度重复时才合并，并在 desc 注明合并了多少条\n" +
                    "- summary 给出一句话总览（发现 N 条异常 / 数据正常 等），不要替模型下结论\n" +
                    "agentName=" + agentName + ", businessTag=" + businessTag + "\n" +
                    "输出严格JSON格式：{\"status_code\":\"success\",\"anomalies\":[{\"level\":\"ERROR|WARN|INFO\"," +
                    "\"time\":\"...\",\"service\":\"...\",\"desc\":\"...\",\"trace_id\":\"...\",\"suspect\":true/false}]," +
                    "\"summary\":\"一句话摘要\"}\n\n原始数据：\n```json\n" + rawData + "\n```";

            Msg userMsg = Msg.builder()
                    .role(MsgRole.USER).name("system")
                    .textContent(prompt)
                    .build();

            ChatResponse resp = chatModel
                    .stream(List.of(userMsg), List.of(), GenerateOptions.builder().build())
                    .blockLast();

            if (resp == null || resp.getContent() == null || resp.getContent().isEmpty()) {
                return fallback(agentName, businessTag, toolResult);
            }
            String reply = resp.getContent().stream()
                    .filter(b -> b instanceof io.agentscope.core.message.TextBlock)
                    .map(b -> ((io.agentscope.core.message.TextBlock) b).getText())
                    .reduce("", String::concat);
            if (reply.isBlank()) return fallback(agentName, businessTag, toolResult);

            int start = reply.indexOf('{');
            int end = reply.lastIndexOf('}');
            if (start < 0 || end < 0) return fallback(agentName, businessTag, toolResult);

            objectMapper.readTree(reply.substring(start, end + 1));
            return reply.substring(start, end + 1);

        } catch (Exception e) {
            log.warn("{} LLM clean failed for {}: {}", agentName, businessTag, e.getMessage());
            return fallback(agentName, businessTag, toolResult);
        }
    }

    private String fallback(String agentName, String businessTag, ToolResult toolResult) {
        try {
            List<AgentObservation.AnomalyItem> items = toolResult.getEntries().stream()
                    .map(e -> AgentObservation.AnomalyItem.builder()
                            .level(e.getLevel()).time(e.getTime()).service(e.getService())
                            .desc(e.getDesc()).traceId(e.getTraceId()).suspect(e.isSuspect())
                            .rawSnippet(e.getRawSnippet()).build())
                    .toList();
            return objectMapper.writeValueAsString(AgentObservation.builder()
                    .agentName(agentName).businessTag(businessTag)
                    .statusCode("success").anomalies(items)
                    .summary("原始数据 " + items.size() + " 条（LLM清洗失败，直接透传）")
                    .build());
        } catch (Exception ex) {
            return "{\"status_code\":\"error\",\"summary\":\"fallback failed\"}";
        }
    }
}
