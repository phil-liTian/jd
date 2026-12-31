package cn.mallcoo.ai.tools.impl;

import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.tools.base.AbstractFunctionTool;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import cn.mallcoo.ai.tools.util.BeijingTimeFormat;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.util.LinkedMultiValueMap;
import org.springframework.util.MultiValueMap;
import org.springframework.web.reactive.function.client.WebClient;
import reactor.core.publisher.Mono;

import java.time.Duration;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 动态业务插件调用工具（统一路径）。
 * extraFilters["plugin"] 传入 BusinessPlugin 实例，
 * ToolRequest.sourceParams 传入 LLM 给出的动态参数（Map<String, Object>，按 plugin:<pluginCode> 隔离后传入）。
 */
@Slf4j
@Component
public class PluginCallTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "plugin";

    @Autowired private WebClient.Builder webClientBuilder;
    @Autowired private ObjectMapper objectMapper;

    @Override
    public String getToolType() { return TOOL_TYPE; }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        Map<String, Object> filters = request.getExtraFilters();
        Object pluginObj = filters != null ? filters.get("plugin") : null;
        if (!(pluginObj instanceof BusinessPlugin plugin)) {
            return blocked(request, "plugin not provided in extraFilters");
        }
        // 插件的 LLM 动态参数走 sourceParams；顶层 userId/mobile/plateNo 常被 LLM 只写在
        // query_data_sources 顶层而未放进 sourceParams["plugin:xxx"]，按声明参数名回填后再校验
        Map<String, Object> pluginParams = enrichPluginParams(plugin, request.getSourceParams(), request);

        // 1. 校验必填参数，缺失时返回 blocked，让 LLM 调用 ask_user 补全后重试
        List<String> missing = validateRequiredParams(plugin, pluginParams);
        if (!missing.isEmpty()) {
            return blocked(request, "缺少必填参数: " + String.join("、", missing)
                    + "，请先通过 ask_user 工具向用户获取后再调用");
        }

        // 2. 按时间窗口查询的插件必须有用户提供的时间区间，禁止用兜底默认时间发起查询
        //    （兜底窗口曾导致停车记录查历史订单返回空的线上问题）
        if (plugin.usesTimeWindow()
                && (request.getTimeWindowStart() == null || request.getTimeWindowEnd() == null)) {
            return blocked(request, "该插件按时间窗口查询，缺少用户提供的时间区间（timeStart/timeEnd），"
                    + "请从用户描述解析或通过 ask_user 向用户获取后再调用");
        }

        String reqJson = null;
        try {
            // 3. URL 支持 ${mallId} 等系统变量插值，可将参数注入 query string
            String url = renderTemplate(plugin.getUrl(), pluginParams, request);
            Duration timeout = Duration.ofSeconds(plugin.getTimeoutSeconds() > 0 ? plugin.getTimeoutSeconds() : 20);
            WebClient client = buildClient(plugin, request.getMpSession());
            HttpExec exec = executeHttp(client, plugin.getMethod(), plugin.getContentType(),
                    url, plugin.getRequestTemplate(), pluginParams, request, timeout);
            JsonNode response = exec.response();
            reqJson = exec.rawRequest();

            if (response == null) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("timeout").entries(List.of())
                        .rawRequest(reqJson).build();
            }

            String rawResp = response.toString();

            // 1. 业务成功码校验：配置了 successCodePath 才检查，未配置则忽略（与标准插件一致）
            //    命中失败码时按标准插件语义返回 error + 具体错误信息（存审计 errorMessage + rawResponse）；
            //    toQueryResult 对 error 只给大模型中性 summary，不把接口报错 message 喂给大模型分析
            String bizError = checkBizSuccess(response, plugin);
            if (bizError != null) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("error")
                        .rawError(bizError)
                        .rawResponse(rawResp)
                        .rawRequest(reqJson)
                        .entries(List.of()).build();
            }

            // 2. 数据判定：配置 dataPath 则导航到该路径，未配置则取整个响应
            //    节点为 null/空数组/空对象 → no_data（与标准插件 total==0 语义一致）
            JsonNode data = extractDataNode(response, plugin);
            if (isNullOrEmptyNode(data)) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("no_data")
                        .blockReason("接口未返回有效数据")
                        .rawResponse(rawResp)
                        .rawRequest(reqJson)
                        .entries(List.of()).build();
            }

            List<ToolResult.LogEntry> entries = toLogEntries(data, request.getBusinessTag());
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode(entries.isEmpty() ? "no_data" : "success")
                    .entries(entries).totalCount(entries.size())
                    .rawResponse(rawResp)
                    .rawRequest(reqJson).build();

        } catch (Exception e) {
            log.error("PluginCallTool failed pluginCode={} businessTag={}",
                    plugin.getPluginCode(), request.getBusinessTag(), e);
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("error").rawError(e.getMessage()).rawRequest(reqJson)
                    .entries(List.of()).build();
        }
    }

    private List<String> validateRequiredParams(BusinessPlugin plugin, Map<String, Object> pluginParams) {
        if (plugin.getParams() == null) return List.of();
        return plugin.getParams().stream()
                .filter(BusinessPlugin.ParamSpec::isRequired)
                .filter(p -> isBlankParam(pluginParams, p.getName()))
                .map(BusinessPlugin.ParamSpec::getName)
                .toList();
    }

    /**
     * 将顶层身份参数回填到插件声明的参数名（兼容 Mobile/mobile、UID/userId 等大小写差异）。
     * LLM 常只传顶层 mobile/userId，而插件 params 声明的是 Mobile/UID，导致误报「缺少必填参数」。
     */
    private Map<String, Object> enrichPluginParams(BusinessPlugin plugin,
                                                   Map<String, Object> sourceParams,
                                                   ToolRequest request) {
        Map<String, Object> resolved = new LinkedHashMap<>();
        if (sourceParams != null) {
            resolved.putAll(sourceParams);
        }
        if (plugin.getParams() == null) {
            fillIdentityAliases(resolved, request);
            return resolved;
        }
        for (BusinessPlugin.ParamSpec spec : plugin.getParams()) {
            String name = spec.getName();
            if (name == null || name.isBlank()) {
                continue;
            }
            // 已有同名或仅大小写不同的 key：规范到声明名（模板常用 ${Mobile}/${UID}）
            if (!isBlankParam(resolved, name)) {
                normalizeParamKey(resolved, name);
                continue;
            }
            String value = resolveIdentityValue(name, resolved, request);
            if (value != null && !value.isBlank()) {
                resolved.put(name, value);
            }
        }
        fillIdentityAliases(resolved, request);
        return resolved;
    }

    /** 将忽略大小写匹配到的值写到声明参数名上 */
    private static void normalizeParamKey(Map<String, Object> resolved, String declaredName) {
        if (resolved.containsKey(declaredName)
                && resolved.get(declaredName) != null
                && !String.valueOf(resolved.get(declaredName)).isBlank()) {
            return;
        }
        for (Map.Entry<String, Object> e : resolved.entrySet()) {
            if (e.getKey() != null && e.getKey().equalsIgnoreCase(declaredName)
                    && e.getValue() != null && !String.valueOf(e.getValue()).isBlank()) {
                resolved.put(declaredName, e.getValue());
                return;
            }
        }
    }

    /** 无 params 声明时也写入常见别名，供模板 ${Mobile}/${UID} 等插值 */
    private void fillIdentityAliases(Map<String, Object> resolved, ToolRequest request) {
        putIfAbsentNonBlank(resolved, "mobile", request.getMobile());
        putIfAbsentNonBlank(resolved, "Mobile", request.getMobile());
        putIfAbsentNonBlank(resolved, "userId", request.getUserId());
        putIfAbsentNonBlank(resolved, "UID", request.getUserId());
        putIfAbsentNonBlank(resolved, "Uid", request.getUserId());
        putIfAbsentNonBlank(resolved, "plateNo", request.getPlateNo());
        putIfAbsentNonBlank(resolved, "PlateNo", request.getPlateNo());
    }

    private static void putIfAbsentNonBlank(Map<String, Object> map, String key, String value) {
        if (value == null || value.isBlank()) return;
        if (isBlankParam(map, key)) {
            map.put(key, value);
        }
    }

    private static boolean isBlankParam(Map<String, Object> params, String name) {
        if (params == null || name == null) return true;
        if (params.containsKey(name) && !String.valueOf(params.get(name)).isBlank()) {
            return false;
        }
        // sourceParams 里已有 mobile，声明却是 Mobile：按忽略大小写视为已提供
        for (Map.Entry<String, Object> e : params.entrySet()) {
            if (e.getKey() != null && e.getKey().equalsIgnoreCase(name)
                    && e.getValue() != null && !String.valueOf(e.getValue()).isBlank()) {
                return false;
            }
        }
        return true;
    }

    /** 按插件参数名从已有 map（忽略大小写）或 ToolRequest 顶层取身份值 */
    private static String resolveIdentityValue(String paramName,
                                               Map<String, Object> resolved,
                                               ToolRequest request) {
        for (Map.Entry<String, Object> e : resolved.entrySet()) {
            if (e.getKey() != null && e.getKey().equalsIgnoreCase(paramName)
                    && e.getValue() != null && !String.valueOf(e.getValue()).isBlank()) {
                return String.valueOf(e.getValue());
            }
        }
        String n = paramName.toLowerCase();
        if ("mobile".equals(n) || "phone".equals(n) || "phoneno".equals(n)) {
            return request.getMobile();
        }
        if ("userid".equals(n) || "uid".equals(n) || "user_id".equals(n)) {
            return request.getUserId();
        }
        if ("plateno".equals(n) || "plate_no".equals(n) || "plate".equals(n)) {
            return request.getPlateNo();
        }
        return null;
    }

    private ToolResult blocked(ToolRequest request, String reason) {
        return ToolResult.builder()
                .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                .statusCode("blocked").blockReason(reason).entries(List.of()).build();
    }

    // ---- 请求体构造 ----

    /**
     * 将 pluginParams 转为表单数据（form/urlencoded 通用）。
     * pluginParams 中的 key-value 直接映射为表单字段，
     * mallId 若未包含则自动补注（plugin 侧接口通常也需要）。
     */
    private MultiValueMap<String, String> buildFormData(Map<String, Object> pluginParams, ToolRequest request) {
        MultiValueMap<String, String> form = new LinkedMultiValueMap<>();
        if (pluginParams != null) {
            pluginParams.forEach((k, v) -> form.add(k, BeijingTimeFormat.formatParamValue(v)));
        }
        if (!form.containsKey("mallId") && request.getMallId() != null) {
            form.add("mallId", String.valueOf(request.getMallId()));
        }
        return form;
    }

    /**
     * 系统自动注入：${mallId}、${startTime}/${StartTime}、${endTime}/${EndTime}（北京时间，以及 URL 中的 query param 变量）
     * 插件专属变量：其余 ${varName} 从 pluginParams 插值
     * 时间窗口为 null 时渲染为空串（不兜底当前时间）：usesTimeWindow 的插件已在前置校验拦截，
     * 能走到这里的 null 只出现在模板不引用时间变量的插件上，替换是无害空操作
     */
    private String renderTemplate(String template, Map<String, Object> pluginParams,
                                  ToolRequest request) {
        if (template == null) return null;
        // 系统时间窗口统一格式化为北京时间（兼容 ${startTime} 与 ${StartTime} 两种占位符）
        String start = BeijingTimeFormat.format(request.getTimeWindowStart());
        String end   = BeijingTimeFormat.format(request.getTimeWindowEnd());

        String result = template
                .replace("${mallId}",    request.getMallId() != null ? String.valueOf(request.getMallId()) : "")
                .replace("${startTime}", start)
                .replace("${endTime}",   end)
                .replace("${StartTime}", start)
                .replace("${EndTime}",   end)
                .replace("${timeStart}", start)
                .replace("${timeEnd}",   end);

        if (pluginParams != null) {
            for (Map.Entry<String, Object> e : pluginParams.entrySet()) {
                result = result.replace("${" + e.getKey() + "}",
                        BeijingTimeFormat.formatParamValue(e.getValue()));
            }
        }
        // 兜底：顶层身份参数（含下游常见大写占位符），避免 ${Mobile}/${UID} 残留字面量
        String uid = request.getUserId() != null ? request.getUserId() : "";
        String mobile = request.getMobile() != null ? request.getMobile() : "";
        String plate = request.getPlateNo() != null ? request.getPlateNo() : "";
        result = result.replace("${userId}", uid)
                       .replace("${UserId}", uid)
                       .replace("${UID}", uid)
                       .replace("${Uid}", uid)
                       .replace("${mobile}", mobile)
                       .replace("${Mobile}", mobile)
                       .replace("${plateNo}", plate)
                       .replace("${PlateNo}", plate);
        return result;
    }

    /**
     * 无 template 时 LLM 可能直接在 sourceParams 传 StartTime/EndTime；
     * 若未提供则回退注入系统时间窗口（已格式化为北京时间）。
     */
    private void applySystemTimeFields(Map<String, Object> bodyMap, ToolRequest request) {
        if (request.getTimeWindowStart() == null || request.getTimeWindowEnd() == null) return;
        String start = BeijingTimeFormat.format(request.getTimeWindowStart());
        String end = BeijingTimeFormat.format(request.getTimeWindowEnd());
        putIfAbsentTime(bodyMap, "StartTime", start);
        putIfAbsentTime(bodyMap, "EndTime", end);
        putIfAbsentTime(bodyMap, "startTime", start);
        putIfAbsentTime(bodyMap, "endTime", end);
        putIfAbsentTime(bodyMap, "timeStart", start);
        putIfAbsentTime(bodyMap, "timeEnd", end);
    }

    private static void putIfAbsentTime(Map<String, Object> map, String key, String value) {
        if (!map.containsKey(key) || isBlankTimeValue(map.get(key))) {
            map.put(key, value);
        }
    }

    /** 空串/null 视为未提供，允许系统时间窗口补注 */
    private static boolean isBlankTimeValue(Object value) {
        return value == null || String.valueOf(value).isBlank();
    }

    /** 模板渲染后再扫一遍 JSON 体，确保 StartTime 等字段不是 ISO T 格式 */
    private String normalizeJsonBodyTimes(String body) {
        if (body == null || body.isBlank()) return body;
        try {
            JsonNode node = objectMapper.readTree(body);
            if (!node.isObject()) return body;
            Map<String, Object> map = objectMapper.convertValue(node, new TypeReference<LinkedHashMap<String, Object>>() {});
            Map<String, Object> normalized = BeijingTimeFormat.normalizeMap(map);
            return objectMapper.writeValueAsString(normalized);
        } catch (Exception e) {
            return body;
        }
    }

    // ---- HTTP 执行 ----

    private WebClient buildClient(BusinessPlugin plugin, String mpSession) {
        WebClient.Builder builder = webClientBuilder.clone()
                .defaultHeader(HttpHeaders.ACCEPT, MediaType.APPLICATION_JSON_VALUE);
        if ("cookie".equalsIgnoreCase(plugin.getAuthType()) && mpSession != null) {
            builder = builder.defaultHeader(HttpHeaders.COOKIE, "mp_session=" + mpSession);
        } else if ("bearer".equalsIgnoreCase(plugin.getAuthType()) && plugin.getBearerToken() != null) {
            builder = builder.defaultHeader(HttpHeaders.AUTHORIZATION, "Bearer " + plugin.getBearerToken());
        }
        return builder.build();
    }

    /** HTTP 执行结果：响应 + 实际请求描述（用于审计 requestParams） */
    private record HttpExec(JsonNode response, String rawRequest) {}

    /**
     * 统一 HTTP 执行入口，按 method + contentType 分发：
     * - GET：URL 已渲染 query string，无请求体
     * - POST json（默认）：requestTemplate 插值后作为 JSON body；无模板则 pluginParams 序列化
     * - POST form：multipart/form-data，pluginParams 直接映射为表单字段
     * - POST urlencoded：application/x-www-form-urlencoded，同 form 字段映射
     * 返回 HttpExec，同时携带实际请求描述（method+渲染后 url+contentType+body）供审计留存。
     */
    private HttpExec executeHttp(WebClient client, String method, String contentType,
                                  String url, String requestTemplate,
                                  Map<String, Object> pluginParams, ToolRequest request,
                                  Duration timeout) throws Exception {
        if ("GET".equalsIgnoreCase(method)) {
            JsonNode resp = client.get().uri(url)
                    .retrieve().bodyToMono(JsonNode.class)
                    .timeout(timeout)
                    .onErrorResume(e -> { log.warn("Plugin GET error: {}", e.getMessage()); return Mono.empty(); })
                    .block();
            return new HttpExec(resp, auditReqDesc("GET", url, "none", null));
        }

        // POST: 按 contentType 构造请求体
        if ("form".equalsIgnoreCase(contentType)) {
            MultiValueMap<String, String> form = buildFormData(pluginParams, request);
            JsonNode resp = client.post().uri(url)
                    .contentType(MediaType.MULTIPART_FORM_DATA)
                    .bodyValue(form)
                    .retrieve().bodyToMono(JsonNode.class)
                    .timeout(timeout)
                    .onErrorResume(e -> { log.warn("Plugin POST form error: {}", e.getMessage()); return Mono.empty(); })
                    .block();
            return new HttpExec(resp, auditReqDesc("POST", url, "form", objectMapper.writeValueAsString(form.toSingleValueMap())));
        } else if ("urlencoded".equalsIgnoreCase(contentType)) {
            MultiValueMap<String, String> form = buildFormData(pluginParams, request);
            JsonNode resp = client.post().uri(url)
                    .contentType(MediaType.APPLICATION_FORM_URLENCODED)
                    .bodyValue(form)
                    .retrieve().bodyToMono(JsonNode.class)
                    .timeout(timeout)
                    .onErrorResume(e -> { log.warn("Plugin POST urlencoded error: {}", e.getMessage()); return Mono.empty(); })
                    .block();
            return new HttpExec(resp, auditReqDesc("POST", url, "urlencoded", objectMapper.writeValueAsString(form.toSingleValueMap())));
        } else {
            // json（默认）
            String body;
            if (requestTemplate != null && !requestTemplate.isBlank()) {
                body = normalizeJsonBodyTimes(renderTemplate(requestTemplate, pluginParams, request));
            } else {
                Map<String, Object> bodyMap = BeijingTimeFormat.normalizeMap(pluginParams);
                bodyMap.putIfAbsent("mallId", request.getMallId());
                applySystemTimeFields(bodyMap, request);
                body = objectMapper.writeValueAsString(bodyMap);
            }
            JsonNode resp = client.post().uri(url)
                    .contentType(MediaType.APPLICATION_JSON)
                    .bodyValue(body)
                    .retrieve().bodyToMono(JsonNode.class)
                    .timeout(timeout)
                    .onErrorResume(e -> { log.warn("Plugin POST json error: {}", e.getMessage()); return Mono.empty(); })
                    .block();
            return new HttpExec(resp, auditReqDesc("POST", url, "json", body));
        }
    }

    /** 构建审计入参描述：method + 渲染后 url + contentType + body（基类 writeAudit 脱敏截断后存入 requestParams） */
    private String auditReqDesc(String method, String url, String contentType, String body) {
        try {
            Map<String, Object> desc = new LinkedHashMap<>();
            desc.put("method", method);
            desc.put("url", url);
            desc.put("contentType", contentType);
            if (body != null) desc.put("body", body);
            return objectMapper.writeValueAsString(desc);
        } catch (Exception e) {
            return null;
        }
    }

    // ---- 响应解析 ----

    /**
     * 检查业务成功码。
     * @return null 表示成功；非 null 返回错误原因字符串（交给 blocked）
     */
    private String checkBizSuccess(JsonNode root, BusinessPlugin plugin) {
        BusinessPlugin.ResponseSpec spec = plugin.getResponseSpec();
        if (spec == null || spec.getSuccessCodePath() == null || spec.getSuccessCodePath().isBlank()) {
            return null;
        }
        JsonNode codeNode = navigatePath(root, spec.getSuccessCodePath());
        if (codeNode == null || codeNode.isMissingNode()) return null;

        String actual = codeNode.asText();
        if (spec.getSuccessCodeValues() != null) {
            for (String v : spec.getSuccessCodeValues().split(",")) {
                if (v.trim().equalsIgnoreCase(actual)) return null;
            }
        }

        // 业务失败：提取错误信息
        if (spec.getErrorMessagePath() != null && !spec.getErrorMessagePath().isBlank()) {
            JsonNode errNode = navigatePath(root, spec.getErrorMessagePath());
            if (errNode != null && !errNode.isNull() && !errNode.isMissingNode()) {
                return errNode.asText();
            }
        }
        return "业务错误码: " + actual;
    }

    /**
     * 提取业务数据节点：dataPath 配置则导航到该路径，未配置则取整个响应。
     * @return 目标节点；配置了 dataPath 但路径缺失返回 null（交由判空处理）
     */
    private JsonNode extractDataNode(JsonNode root, BusinessPlugin plugin) {
        BusinessPlugin.ResponseSpec spec = plugin.getResponseSpec();
        if (spec == null || spec.getDataPath() == null || spec.getDataPath().isBlank()) {
            return root;
        }
        JsonNode extracted = navigatePath(root, spec.getDataPath());
        return (extracted == null || extracted.isMissingNode()) ? null : extracted;
    }

    /** 判断节点是否无有效数据：null、missing、空数组、空对象 */
    private boolean isNullOrEmptyNode(JsonNode node) {
        if (node == null || node.isMissingNode() || node.isNull()) return true;
        if (node.isArray() && node.isEmpty()) return true;
        if (node.isObject() && node.isEmpty()) return true;
        return false;
    }

    /**
     * 将数据节点转为日志记录：数组 → 每元素一条；对象/标量 → 整体作为单条记录。
     * desc 用 truncate(raw, 8000) 前 N 截断（对 JSON 友好）；rawSnippet 置 null（不重复喂 LLM，审计留存靠 rawResponse）。
     * 单条上限 8000：插件业务数据多为结构化 JSON，原 400 截断砍掉绝大部分字段，放宽后由 llmClean 总量(30000)再收束。
     */
    private List<ToolResult.LogEntry> toLogEntries(JsonNode data, String businessTag) {
        if (data.isArray()) {
            if (data.isEmpty()) return List.of();
            List<ToolResult.LogEntry> entries = new ArrayList<>();
            for (JsonNode item : data) {
                entries.add(toPluginEntry(item));
            }
            return entries;
        }
        return List.of(toPluginEntry(data));
    }

    private ToolResult.LogEntry toPluginEntry(JsonNode item) {
        String raw = item.toString();
        String desc = prependUserIdentityHint(item) + truncate(raw, 8000);
        return ToolResult.LogEntry.builder()
                .level("INFO").service("plugin")
                .desc(desc).rawSnippet(null).suspect(false).build();
    }

    /**
     * 用户中心 getUser/getUserForOpen 类对象：在 JSON 前标明本人 UID=ID，
     * 避免 LLM 误把 InvitedUID（邀请人，常为 0）当成会员 UID。
     */
    private static String prependUserIdentityHint(JsonNode item) {
        if (item == null || !item.isObject()) return "";
        JsonNode idNode = firstNonNull(item, "ID", "Uid", "UID", "UserID");
        JsonNode mobileNode = firstNonNull(item, "Mobile", "mobile");
        if (idNode == null || idNode.isNull()) return "";
        // 同时有手机号或昵称时更像会员档案；避免误伤其它带 ID 的业务对象
        if (mobileNode == null && firstNonNull(item, "NickName", "UserName", "MallcooNo") == null) {
            return "";
        }
        // 文案刻意不用 "userId=数字" / "UID=数字"：基类脱敏会把其抹成 ***UID***
        StringBuilder sb = new StringBuilder("【会员身份】本人用户ID(取自返回字段ID)=");
        sb.append(idNode.asText());
        if (mobileNode != null && !mobileNode.isNull()) {
            sb.append("，手机号=").append(mobileNode.asText());
        }
        JsonNode nick = firstNonNull(item, "NickName", "UserName", "Name");
        if (nick != null && !nick.isNull() && !nick.asText().isBlank()) {
            sb.append("，昵称=").append(nick.asText());
        }
        JsonNode card = item.get("MallcooNo");
        if (card != null && !card.isNull()) {
            sb.append("，会员卡号MallcooNo=").append(card.asText());
        }
        JsonNode status = item.get("Status");
        if (status != null && !status.isNull()) {
            sb.append("，状态Status=").append(status.asText());
        }
        if (item.has("InvitedUID")) {
            sb.append("；InvitedUID仅为邀请人ID不可当作本人用户ID");
        }
        sb.append("。后续 query_data_sources 顶层 userId 必须填此本人用户ID。\n");
        return sb.toString();
    }

    private static JsonNode firstNonNull(JsonNode obj, String... fields) {
        for (String f : fields) {
            JsonNode n = obj.get(f);
            if (n != null && !n.isNull()) return n;
        }
        return null;
    }

    /** 按点分路径导航 JsonNode，支持 "$.d.Records" 或 "d.Records" */
    private JsonNode navigatePath(JsonNode root, String path) {
        if (path == null) return null;
        String[] parts = path.replaceFirst("^\\$\\.?", "").split("\\.");
        JsonNode current = root;
        for (String part : parts) {
            if (current == null || current.isMissingNode()) return null;
            current = current.get(part.replaceAll("\\[\\*\\]$", ""));
        }
        return current;
    }
}
