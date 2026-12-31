package com.mallcoo.agent.service;

import org.junit.jupiter.api.Test;
import org.springframework.web.reactive.function.client.WebClient;

import java.util.Map;
import java.util.Set;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

class ReplayRequestToolTest {
    private final ReplayRequestTool tool = new ReplayRequestTool(WebClient.builder());

    @Test
    void rejectsUrlOutsideSnapshot() {
        ToolContext context = new ToolContext("s1", Set.of("https://example.com/api"), Map.of());
        Map<String, Object> result = tool.run(
                Map.of("url", "https://example.com/internal", "method", "GET"), context);
        assertEquals("error", result.get("status"));
        assertTrue(String.valueOf(result.get("error")).contains("not in captured requests"));
    }

    @Test
    void rejectsMethodMismatch() {
        String url = "https://example.com/api";
        ToolContext context = new ToolContext("s1", Set.of(url), Map.of(
                url, Map.of("url", url, "method", "GET")));
        Map<String, Object> result = tool.run(Map.of("url", url, "method", "POST"), context);
        assertEquals("error", result.get("status"));
        assertTrue(String.valueOf(result.get("error")).contains("method mismatch"));
    }
}
