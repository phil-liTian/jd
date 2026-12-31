package com.mallcoo.agent.service;

import org.springframework.stereotype.Service;
import org.springframework.web.reactive.function.client.WebClient;

import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.LinkedHashMap;
import java.util.Map;

@Service
public class ReplayRequestTool {
    private static final int MAX_BODY = 8192;
    private final WebClient client;

    public ReplayRequestTool(WebClient.Builder builder) {
        this.client = builder.build();
    }

    public Map<String, Object> run(Map<String, Object> args, ToolContext context) {
        String url = String.valueOf(args.getOrDefault("url", ""));
        String method = String.valueOf(args.getOrDefault("method", "")).toUpperCase();
        long start = System.nanoTime();
        if (url.isBlank() || method.isBlank()) return error("missing url or method", 0);
        if (!context.requestUrls().contains(url)) return error("URL not in captured requests", 0);
        Map<String, Object> original = context.requestsByUrl().getOrDefault(url, Map.of());
        String originalMethod = String.valueOf(original.getOrDefault("method", "")).toUpperCase();
        if (!method.equals(originalMethod)) return error("method mismatch (original=" + original.get("method") + ")", 0);

        try {
            Map<String, Object> responseResult = client.method(org.springframework.http.HttpMethod.valueOf(method))
                    .uri(url)
                    .bodyValue(original.getOrDefault("body", new byte[0]))
                    .exchangeToMono(response -> response.bodyToMono(byte[].class)
                            .defaultIfEmpty(new byte[0])
                            .map(body -> {
                                String text = new String(body, StandardCharsets.UTF_8);
                                Map<String, Object> result = new LinkedHashMap<>();
                                result.put("status", response.statusCode().value());
                                result.put("headers", response.headers().asHttpHeaders().toSingleValueMap());
                                result.put("body", text.substring(0, Math.min(text.length(), MAX_BODY)));
                                result.put("body_truncated", text.length() > MAX_BODY);
                                result.put("duration_ms", elapsed(start));
                                return body("ok", result, null);
                            }))
                    .block(Duration.ofSeconds(30));
            return responseResult == null ? error("empty response", elapsed(start)) : responseResult;
        } catch (Exception exception) {
            return error("http error: " + exception.getClass().getSimpleName() + ": " + exception.getMessage(), elapsed(start));
        }
    }

    private Map<String, Object> error(String message, long duration) {
        Map<String, Object> value = body("error", null, message);
        value.put("duration_ms", duration);
        return value;
    }

    private Map<String, Object> body(String status, Object result, String error) {
        Map<String, Object> value = new LinkedHashMap<>();
        value.put("status", status);
        value.put("result", result);
        value.put("error", error);
        return value;
    }

    private long elapsed(long start) {
        return (System.nanoTime() - start) / 1_000_000;
    }
}
