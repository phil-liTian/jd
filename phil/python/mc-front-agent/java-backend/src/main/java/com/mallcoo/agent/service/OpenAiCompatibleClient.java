package com.mallcoo.agent.service;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.core.type.TypeReference;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.http.HttpHeaders;
import org.springframework.http.codec.ServerSentEvent;
import org.springframework.stereotype.Service;
import org.springframework.web.reactive.function.client.WebClient;

import java.util.Comparator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.function.Consumer;

@Service
public class OpenAiCompatibleClient {
    private final WebClient client;
    private final ObjectMapper mapper;
    private final String model;
    private final int maxTokens;
    private final double temperature;

    public OpenAiCompatibleClient(
            WebClient.Builder builder,
            ObjectMapper mapper,
            @Value("${agent.llm.base-url}") String baseUrl,
            @Value("${agent.llm.api-key}") String apiKey,
            @Value("${agent.llm.model}") String model,
            @Value("${agent.llm.max-tokens}") int maxTokens,
            @Value("${agent.llm.temperature}") double temperature
    ) {
        this.client = builder.baseUrl(baseUrl.replaceAll("/$", ""))
                .defaultHeader(HttpHeaders.AUTHORIZATION, "Bearer " + apiKey)
                .build();
        this.mapper = mapper;
        this.model = model;
        this.maxTokens = maxTokens;
        this.temperature = temperature;
    }

    public ChatTurn stream(List<Map<String, Object>> messages, boolean enableTools, Consumer<String> onText) {
        Map<String, Object> payload = new LinkedHashMap<>();
        payload.put("model", model);
        payload.put("messages", messages);
        payload.put("stream", true);
        payload.put("max_tokens", maxTokens);
        payload.put("temperature", temperature);
        if (enableTools) {
            payload.put("tools", ToolDefinitions.specs());
            payload.put("tool_choice", "auto");
        }

        StringBuilder content = new StringBuilder();
        Map<Integer, MutableToolCall> calls = new LinkedHashMap<>();
        Iterable<ServerSentEvent<String>> events = client.post()
                .uri("/chat/completions")
                .bodyValue(payload)
                .retrieve()
                .bodyToFlux(new ParameterizedTypeReference<ServerSentEvent<String>>() {})
                .toIterable();

        for (ServerSentEvent<String> event : events) {
            String data = event.data();
            if (data == null || data.isBlank() || "[DONE]".equals(data)) continue;
            try {
                JsonNode root = mapper.readTree(data);
                JsonNode delta = root.path("choices").path(0).path("delta");
                JsonNode text = delta.get("content");
                if (text != null && !text.isNull() && !text.asText().isEmpty()) {
                    content.append(text.asText());
                    onText.accept(text.asText());
                }
                for (JsonNode tool : delta.path("tool_calls")) {
                    int index = tool.path("index").asInt(0);
                    MutableToolCall call = calls.computeIfAbsent(index, ignored -> new MutableToolCall());
                    if (tool.hasNonNull("id")) call.id.append(tool.get("id").asText());
                    JsonNode function = tool.path("function");
                    if (function.hasNonNull("name")) call.name.append(function.get("name").asText());
                    if (function.hasNonNull("arguments")) call.arguments.append(function.get("arguments").asText());
                }
            } catch (Exception exception) {
                throw new IllegalStateException("Invalid LLM stream event", exception);
            }
        }

        List<ToolCall> resultCalls = calls.entrySet().stream()
                .sorted(Map.Entry.comparingByKey(Comparator.naturalOrder()))
                .map(entry -> entry.getValue().toToolCall(mapper))
                .toList();
        return new ChatTurn(content.toString(), resultCalls);
    }

    public record ChatTurn(String content, List<ToolCall> toolCalls) {}
    public record ToolCall(String id, String name, Map<String, Object> arguments) {
        public Map<String, Object> asOpenAi() {
            return Map.of(
                    "id", id,
                    "type", "function",
                    "function", Map.of("name", name, "arguments", argumentsJson())
            );
        }

        private String argumentsJson() {
            try {
                return new ObjectMapper().writeValueAsString(arguments);
            } catch (Exception exception) {
                return "{}";
            }
        }
    }

    private static class MutableToolCall {
        final StringBuilder id = new StringBuilder();
        final StringBuilder name = new StringBuilder();
        final StringBuilder arguments = new StringBuilder();

        ToolCall toToolCall(ObjectMapper mapper) {
            Map<String, Object> args = new LinkedHashMap<>();
            if (!arguments.isEmpty()) {
                try {
                    args.putAll(mapper.readValue(arguments.toString(), new TypeReference<Map<String, Object>>() {}));
                } catch (Exception ignored) {
                    args.put("_raw", arguments.toString());
                }
            }
            return new ToolCall(id.toString(), name.toString(), args);
        }
    }
}
