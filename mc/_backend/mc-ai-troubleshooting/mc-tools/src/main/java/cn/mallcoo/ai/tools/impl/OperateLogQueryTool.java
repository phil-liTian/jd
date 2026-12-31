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
 * 人工操作日志查询工具（某张表或某条记录的近期修改记录）。
 *
 * 接口契约（POST mallcoo.tools.operate-log-url = /api/bizlog/bizlog/getLatestAndAdjacentLogRecord）：
 *   请求：{bzTypeId(必填,数字业务ID,下游契约 Integer), mallID(必填), startTime(必填), endTime(必填),
 *          tableName(与 bzRefID 二选一), bzRefID(与 tableName 二选一)}
 *   响应：{m:1, e:"", d:{paging, data:[]}}  —— 与同体系 {m,e,d} 一致
 *
 * bzTypeId 取 operateLogConfig.bizId（未配则回退 businessCode）；非数字值在 validateRequired 拦截
 * 为 blocked（下游 Integer 反序列化会失败）。tableName/bzRefID 由 LLM 经
 * query_data_sources 的同名参数 → extraFilters 传入（记录级标识，二选一）。
 * 业务级开关由 ParallelQueryDispatcher.checkEnabled 基于 operateLogConfig.enabled 门控（默认关闭）。
 * data[] 条目结构未固定，防御性解析：先试 entity.body 范式（参考 BizLog），再试扁平字段，兜底整 JSON。
 */
@Slf4j
@Component
public class OperateLogQueryTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "operate_log";
    private static final DateTimeFormatter FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")
            .withZone(java.time.ZoneId.of("Asia/Shanghai"));

    @Value("${mallcoo.tools.operate-log-url}")
    private String operateLogUrl;

    @Autowired
    private WebClient.Builder webClientBuilder;

    @Override
    public String getToolType() {
        return TOOL_TYPE;
    }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        BusinessConfig config = configService.getByCode(request.getBusinessTag()).orElseThrow();
        // bzTypeId 优先取 operateLogConfig.bizId，未配置则回退 businessCode
        BusinessConfig.OperateLogConfig operateLog = config.getOperateLogConfig();
        String bzTypeId = (operateLog != null && operateLog.getBizId() != null && !operateLog.getBizId().isBlank())
                ? operateLog.getBizId() : config.getBusinessCode();

        // 必填校验：mallID / 时间范围 / tableName 与 bzRefID 二选一
        String block = validateRequired(request, bzTypeId);
        if (block != null) {
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("blocked").blockReason(block)
                    .entries(List.of()).build();
        }

        String reqJson = null;
        try {
            WebClient client = buildClient(operateLogUrl, request.getMpSession());
            Object body = buildRequestBody(request, bzTypeId);
            reqJson = objectMapper.writeValueAsString(body);

            JsonNode response = client.post()
                    .bodyValue(body)
                    .retrieve()
                    .bodyToMono(JsonNode.class)
                    .timeout(Duration.ofSeconds(15))
                    .onErrorResume(e -> {
                        log.warn("OperateLog request failed for {}: {}", request.getBusinessTag(), e.getMessage());
                        return Mono.empty();
                    })
                    .block();

            if (response == null) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("timeout").entries(List.of())
                        .rawRequest(reqJson).build();
            }

            String rawResp = response.toString();
            int m = response.path("m").asInt(-1);
            if (m != 1) {
                String e = response.path("e").asText("");
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("error")
                        .rawError(e.isBlank() ? "操作日志接口调用失败" : e)
                        .rawResponse(rawResp).rawRequest(reqJson)
                        .entries(List.of()).build();
            }
            JsonNode data = response.path("d").path("data");
            if (!data.isArray() || data.isEmpty()) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("no_data").blockReason("未找到操作记录")
                        .rawResponse(rawResp).rawRequest(reqJson)
                        .entries(List.of()).build();
            }
            List<ToolResult.LogEntry> entries = parseEntries(data, request.getBusinessTag());
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("success").entries(entries)
                    .hasMore(entries.size() >= 50).totalCount(entries.size())
                    .rawRequest(reqJson).build();

        } catch (Exception e) {
            log.error("OperateLog execute error for {}", request.getBusinessTag(), e);
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("error").rawError(e.getMessage()).rawRequest(reqJson)
                    .entries(List.of()).build();
        }
    }

    /** 必填校验：返回 null 表示通过，非 null 为拦截原因 */
    private String validateRequired(ToolRequest req, String bzTypeId) {
        if (bzTypeId == null || bzTypeId.isBlank())
            return "operateLogConfig 未配置 bizId（且 businessCode 为空）";
        // 下游契约 GetLatestAndAdjacentLogRequest.bzTypeId 为 Integer，非数字配置在此拦截，
        // 避免透传到下游报反序列化错误（曾因 bizId 被误配为业务名 "user" 触发线上 5000 错）
        if (!bzTypeId.matches("\\d+"))
            return "operateLogConfig.bizId 配置非法：'" + bzTypeId
                    + "' 不是数字业务ID（下游契约要求 Integer），请在业务配置中修正为操作日志平台分配的数字ID";
        if (req.getMallId() == null)
            return "mallId 缺失（会话未获取到项目ID，请重新登录）";
        if (req.getTimeWindowStart() == null || req.getTimeWindowEnd() == null)
            return "查询时间范围缺失";
        String tableName = strExtra(req, "tableName");
        String bzRefID = strExtra(req, "bzRefID");
        if ((tableName == null || tableName.isBlank()) && (bzRefID == null || bzRefID.isBlank()))
            return "tableName 与 bzRefID 至少需提供一个（记录级标识，请经 query_data_sources 传入）";
        return null;
    }

    /**
     * 标准请求体（按 getLatestAndAdjacentLogRecord 契约）：
     * 必填：bzTypeId / mallID / startTime / endTime
     * 二选一：tableName / bzRefID
     */
    private Object buildRequestBody(ToolRequest req, String bzTypeId) {
        Map<String, Object> body = new LinkedHashMap<>();
        // 下游契约为 Integer，按数字发送（validateRequired 已保证纯数字）
        body.put("bzTypeId", Long.parseLong(bzTypeId));
        body.put("mallID", String.valueOf(req.getMallId()));
        body.put("startTime", FMT.format(req.getTimeWindowStart()));
        body.put("endTime", FMT.format(req.getTimeWindowEnd()));
        String tableName = strExtra(req, "tableName");
        String bzRefID = strExtra(req, "bzRefID");
        if (tableName != null && !tableName.isBlank()) body.put("tableName", tableName);
        if (bzRefID != null && !bzRefID.isBlank()) body.put("bzRefID", bzRefID);
        return body;
    }

    /**
     * 解析 d.data[] 为字段级变更记录。
     *
     * 真实契约：data[] 每项 = {bzRefId(主键ID), bsonDoc(记录详情), tableName(表名), operateTime(操作时间)}。
     * 核心价值：同 bzRefId 的多条记录按 operateTime 排序，相邻两条 bsonDoc 做 field-level diff，
     * 得出"该记录在此时间点改了哪些字段（旧值→新值）"。
     *
     * 兜底：bsonDoc 缺失或非对象时，退化为单条记录摘要。
     */
    private List<ToolResult.LogEntry> parseEntries(JsonNode dataArray, String businessTag) {
        // 1. 收集有效记录（含 bzRefId + bsonDoc）
        List<RecordItem> items = new ArrayList<>();
        for (JsonNode item : dataArray) {
            String bzRefId = item.path("bzRefId").asText("");
            String tableName = item.path("tableName").asText("");
            String operateTime = item.path("operateTime").asText("");
            JsonNode bsonDoc = item.path("bsonDoc");
            // bsonDoc 可能是对象、或 JSON 字符串
            JsonNode doc = normalizeDoc(bsonDoc);
            items.add(new RecordItem(bzRefId, tableName, operateTime, doc, item));
        }

        // 2. 按 (tableName, bzRefId) 分组，组内按 operateTime 排序，逐条与前一条 diff
        Map<String, List<RecordItem>> groups = new LinkedHashMap<>();
        for (RecordItem ri : items) {
            String key = ri.tableName + "|" + ri.bzRefId;
            groups.computeIfAbsent(key, k -> new ArrayList<>()).add(ri);
        }

        List<ToolResult.LogEntry> entries = new ArrayList<>();
        for (List<RecordItem> group : groups.values()) {
            group.sort(Comparator.comparing(r -> r.operateTime));
            RecordItem prev = null;
            for (RecordItem cur : group) {
                String desc = buildChangeDesc(cur, prev);
                entries.add(ToolResult.LogEntry.builder()
                        .level("INFO").time(cur.operateTime).service(businessTag)
                        .desc(truncate(desc))
                        .suspect(isFrequentEdit(prev, cur))
                        .rawSnippet(truncate(cur.raw.toString()))
                        .build());
                prev = cur;
            }
        }
        return entries;
    }

    /** bsonDoc 归一化为 JsonNode 对象：已是对象直接用；是字符串尝试解析；缺失返回 null */
    private JsonNode normalizeDoc(JsonNode bsonDoc) {
        if (bsonDoc == null || bsonDoc.isMissingNode() || bsonDoc.isNull()) return null;
        if (bsonDoc.isObject()) return bsonDoc;
        if (bsonDoc.isTextual()) {
            try { return objectMapper.readTree(bsonDoc.asText()); }
            catch (Exception e) { return null; }
        }
        return null;
    }

    /**
     * 构造字段级变更描述：
     * - 有前一条：diff bsonDoc，列出变更字段（旧值→新值 / 新增 / 删除）
     * - 无前一条（组内首条）：列出记录关键摘要
     */
    private String buildChangeDesc(RecordItem cur, RecordItem prev) {
        String head = "表[" + cur.tableName + "] 记录[" + cur.bzRefId + "] " + cur.operateTime;
        if (prev == null || prev.doc == null) {
            return head + " 初始记录: " + summarizeDoc(cur.doc);
        }
        if (cur.doc == null) {
            return head + " (无 bsonDoc)";
        }
        List<String> changes = diffFields(prev.doc, cur.doc);
        if (changes.isEmpty()) return head + " 无字段变更";
        return head + " 修改: " + String.join(", ", changes);
    }

    /** 顶层字段 diff：返回 "field: old→new" / "field: (新增) new" / "field: (删除) old" 列表 */
    private List<String> diffFields(JsonNode prev, JsonNode cur) {
        List<String> changes = new ArrayList<>();
        Set<String> keys = new TreeSet<>();
        prev.fieldNames().forEachRemaining(keys::add);
        cur.fieldNames().forEachRemaining(keys::add);
        for (String k : keys) {
            JsonNode p = prev.get(k);
            JsonNode c = cur.get(k);
            if (p == null && c != null) {
                changes.add(k + ": (新增) " + shortVal(c));
            } else if (p != null && c == null) {
                changes.add(k + ": (删除) " + shortVal(p));
            } else if (!Objects.equals(p, c)) {
                changes.add(k + ": " + shortVal(p) + " → " + shortVal(c));
            }
        }
        return changes;
    }

    /** 字段值短摘要：标量直接 toString，对象/数组显示类型+长度，超 60 字符截断 */
    private static String shortVal(JsonNode v) {
        if (v == null || v.isNull()) return "null";
        if (v.isTextual()) {
            String s = v.asText();
            return "\"" + (s.length() > 60 ? s.substring(0, 60) + "…" : s) + "\"";
        }
        if (v.isObject()) return "{对象 " + v.size() + "字段}";
        if (v.isArray()) return "[数组 " + v.size() + "项]";
        return v.asText();
    }

    /** 初始记录摘要：取前 5 个顶层字段 key=value */
    private static String summarizeDoc(JsonNode doc) {
        if (doc == null) return "(无)";
        List<String> parts = new ArrayList<>();
        Iterator<String> it = doc.fieldNames();
        int n = 0;
        while (it.hasNext() && n < 5) {
            String k = it.next();
            parts.add(k + "=" + shortVal(doc.get(k)));
            n++;
        }
        return parts.isEmpty() ? "(空)" : String.join(", ", parts);
    }

    /** 短时间内（<60s）连续修改同一记录标记为可疑（频繁编辑） */
    private static boolean isFrequentEdit(RecordItem prev, RecordItem cur) {
        if (prev == null) return false;
        try {
            long a = java.time.Instant.parse(prev.operateTime.replace(' ', 'T') + "Z").toEpochMilli();
            long b = java.time.Instant.parse(cur.operateTime.replace(' ', 'T') + "Z").toEpochMilli();
            return Math.abs(b - a) < 60_000;
        } catch (Exception e) {
            return false;
        }
    }

    /** 单条记录的解析中间结构 */
    private static final class RecordItem {
        final String bzRefId;
        final String tableName;
        final String operateTime;
        final JsonNode doc;
        final JsonNode raw;
        RecordItem(String bzRefId, String tableName, String operateTime, JsonNode doc, JsonNode raw) {
            this.bzRefId = bzRefId; this.tableName = tableName;
            this.operateTime = operateTime; this.doc = doc; this.raw = raw;
        }
    }

    private static String strExtra(ToolRequest req, String key) {
        if (req.getExtraFilters() == null) return null;
        Object v = req.getExtraFilters().get(key);
        return v == null ? null : v.toString();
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
}
