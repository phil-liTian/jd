package com.mallcoo.agent.service;

import java.util.List;
import java.util.Map;
import java.util.Set;

public final class ToolDefinitions {
    private ToolDefinitions() {}

    public static final Set<String> REMOTE = Set.of("capture_console", "capture_network", "read_dom");

    public static List<Map<String, Object>> specs() {
        return List.of(
                function("capture_console", "抓取页面 console 日志。当诊断涉及 JS 报错、白屏、渲染异常时使用。", Map.of(
                        "type", "object",
                        "properties", Map.of(
                                "level", Map.of("type", "string", "enum", List.of("error", "warn", "all"), "default", "error", "description", "日志级别过滤"),
                                "limit", Map.of("type", "integer", "default", 50, "description", "最多返回条数")
                        )
                )),
                function("capture_network", "按 URL 过滤补抓网络请求(更完整的 headers/body)。当前快照只存 200 字符,需更多时使用。", Map.of(
                        "type", "object",
                        "properties", Map.of(
                                "url_filter", Map.of("type", "string", "description", "URL 子串匹配,空字符串表示不过滤"),
                                "limit", Map.of("type", "integer", "default", 10, "description", "最多返回条数")
                        )
                )),
                function("read_dom", "读取页面 DOM 片段。当涉及样式错乱、结构问题时使用。", Map.of(
                        "type", "object",
                        "properties", Map.of(
                                "selector", Map.of("type", "string", "default", "body", "description", "CSS 选择器"),
                                "limit", Map.of("type", "integer", "default", 5000, "description", "返回 HTML 最大字符数")
                        )
                )),
                function("replay_request", "重放某个原始请求快照里的请求,获取后端真实响应。当怀疑后端 500 / 数据错误时使用。", Map.of(
                        "type", "object",
                        "properties", Map.of(
                                "url", Map.of("type", "string"),
                                "method", Map.of("type", "string", "description", "HTTP method, 必须与原快照一致")
                        ),
                        "required", List.of("url", "method")
                ))
        );
    }

    private static Map<String, Object> function(String name, String description, Map<String, Object> parameters) {
        return Map.of("type", "function", "function", Map.of(
                "name", name,
                "description", description,
                "parameters", parameters
        ));
    }
}
