package cn.mallcoo.ai.tools.impl;

import cn.mallcoo.ai.tools.base.AbstractFunctionTool;
import cn.mallcoo.ai.tools.model.ToolRequest;
import cn.mallcoo.ai.tools.model.ToolResult;
import com.fasterxml.jackson.databind.JsonNode;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.stereotype.Component;
import org.springframework.web.reactive.function.client.WebClient;
import reactor.core.publisher.Mono;

import java.time.Duration;
import java.util.List;

/**
 * 应用服务器日志（ops 组件状态）查询工具。
 * 全局工具，不依赖业务配置中的路由。URL 配置在 application.yml。
 */
@Slf4j
@Component
public class ServerLogQueryTool extends AbstractFunctionTool {

    private static final String TOOL_TYPE = "server_health";

    @Value("${mallcoo.tools.server-log-url}")
    private String serverLogUrl;

    @Autowired
    private WebClient.Builder webClientBuilder;

    @Override
    public String getToolType() {
        return TOOL_TYPE;
    }

    /** SaaS 全局工具，不依赖任何业务配置 */
    @Override
    protected boolean requiresBusinessConfig() {
        return false;
    }

    @Override
    protected ToolResult executeInternal(ToolRequest request) {
        String mpSession = request.getMpSession();
        String cookieHeader = (mpSession != null && !mpSession.isBlank())
                ? "mp_session=" + mpSession : null;

        try {
            WebClient.Builder builder = webClientBuilder.clone().baseUrl(serverLogUrl);
            if (cookieHeader != null) builder.defaultHeader(HttpHeaders.COOKIE, cookieHeader);
            WebClient client = builder.build();

            JsonNode response = client.get()
                    .retrieve()
                    .bodyToMono(JsonNode.class)
                    .timeout(Duration.ofSeconds(10))
                    .onErrorResume(e -> {
                        log.warn("ServerLog request failed: {}", e.getMessage());
                        return Mono.empty();
                    })
                    .block();

            if (response == null) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("timeout").entries(List.of()).build();
            }

            String rawResp = response.toString();
            int m = response.path("m").asInt(-1);
            // m != 1：接口报错，错误信息 e 仅落审计（rawError），不喂给大模型
            // （ParallelQueryDispatcher 对 error 只给状态级 summary，具体报错留审计回溯）
            if (m != 1) {
                String e = response.path("e").asText("");
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("error")
                        .rawError(e.isBlank() ? "服务器健康状态接口调用失败" : e)
                        .rawResponse(rawResp)
                        .entries(List.of()).build();
            }

            // m == 1：解析 d.data 健康检查结果（{has_issues, check_time, total_count, message}）
            JsonNode data = response.path("d").path("data");
            if (data.isMissingNode() || !data.isObject()) {
                return ToolResult.builder()
                        .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                        .statusCode("no_data").blockReason("健康检查结果为空")
                        .rawResponse(rawResp).entries(List.of()).build();
            }
            boolean hasIssues = data.path("has_issues").asBoolean(false);
            String message   = data.path("message").asText("");
            String checkTime = data.path("check_time").asText("");

            ToolResult.LogEntry entry = ToolResult.LogEntry.builder()
                    .level(hasIssues ? "ERROR" : "INFO")
                    .time(checkTime).service("ops")
                    .desc(truncate(message)).suspect(hasIssues)
                    .rawSnippet(truncate(rawResp))
                    .build();

            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("success").entries(List.of(entry)).totalCount(1).build();

        } catch (Exception e) {
            log.error("ServerLog execute error", e);
            return ToolResult.builder()
                    .toolType(TOOL_TYPE).businessTag(request.getBusinessTag())
                    .statusCode("error").rawError(e.getMessage()).entries(List.of()).build();
        }
    }
}
