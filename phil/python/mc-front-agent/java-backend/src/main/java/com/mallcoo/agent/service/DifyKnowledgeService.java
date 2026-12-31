package com.mallcoo.agent.service;

import com.fasterxml.jackson.databind.JsonNode;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.stereotype.Service;
import org.springframework.web.reactive.function.client.WebClient;

import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Service
public class DifyKnowledgeService {
    private static final Logger log = LoggerFactory.getLogger(DifyKnowledgeService.class);
    private final String baseUrl;
    private final String apiKey;
    private final String datasetId;
    private final String strategy;
    private final int topK;
    private final WebClient.Builder builder;

    public DifyKnowledgeService(
            @Value("${agent.dify.base-url}") String baseUrl,
            @Value("${agent.dify.api-key}") String apiKey,
            @Value("${agent.dify.dataset-id}") String datasetId,
            @Value("${agent.dify.retrieve-strategy}") String strategy,
            @Value("${agent.dify.top-k}") int topK,
            WebClient.Builder builder
    ) {
        this.baseUrl = baseUrl.replaceAll("/$", "");
        this.apiKey = apiKey;
        this.datasetId = datasetId;
        this.strategy = strategy;
        this.topK = topK;
        this.builder = builder;
    }

    public List<Map<String, Object>> search(String query) {
        if (baseUrl.isBlank() || apiKey.isBlank() || datasetId.isBlank()) {
            log.warn("Dify knowledge is not configured, skipping retrieval");
            return List.of();
        }
        try {
            JsonNode data = builder.baseUrl(baseUrl).build().post()
                    .uri("/datasets/{datasetId}/retrieve", datasetId)
                    .header(HttpHeaders.AUTHORIZATION, "Bearer " + apiKey)
                    .bodyValue(Map.of(
                            "query", query,
                            "retrieve_strategy", strategy,
                            "top_k", topK,
                            "score_threshold_enabled", false
                    ))
                    .retrieve()
                    .bodyToMono(JsonNode.class)
                    .block();
            List<Map<String, Object>> results = new ArrayList<>();
            if (data == null) return results;
            for (JsonNode record : data.path("records")) {
                JsonNode segment = record.path("segment");
                JsonNode document = segment.path("document");
                Map<String, Object> item = new LinkedHashMap<>();
                item.put("content", segment.path("content").asText(""));
                item.put("document_name", document.path("name").asText("未知文档"));
                item.put("document_id", nullableText(document.get("id")));
                item.put("segment_id", nullableText(segment.get("id")));
                item.put("score", record.path("score").asDouble(0));
                results.add(item);
            }
            return results;
        } catch (Exception exception) {
            log.error("Dify retrieve failed", exception);
            return List.of();
        }
    }

    private String nullableText(JsonNode node) {
        return node == null || node.isNull() ? null : node.asText();
    }
}
