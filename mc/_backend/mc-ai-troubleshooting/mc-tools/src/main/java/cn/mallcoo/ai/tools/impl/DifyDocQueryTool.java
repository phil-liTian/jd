package cn.mallcoo.ai.tools.impl;

import cn.mallcoo.ai.storage.document.QueryAudit;
import cn.mallcoo.ai.storage.repository.QueryAuditRepository;
import cn.mallcoo.ai.tools.model.ToolRequest;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.web.reactive.function.client.WebClient;
import org.springframework.web.reactive.function.client.WebClientResponseException;

import java.time.Duration;
import java.time.Instant;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeoutException;

/**
 * Dify 向量文档检索工具（仅 Master 可调用）。
 * 调用 Dify Dataset 检索 API，按 businessTag 过滤知识库，返回相关文档片段。
 * 不做 LLM 清洗，原文返回片段。
 * <p>
 * 审计 statusCode：success（有命中）/ no_data（接口成功但无片段）/ timeout / error（真失败）。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class DifyDocQueryTool {

    private static final String TOOL_TYPE = "dify_doc";
    private static final String STATUS_SUCCESS = "success";
    private static final String STATUS_NO_DATA = "no_data";
    private static final String STATUS_TIMEOUT = "timeout";
    private static final String STATUS_ERROR = "error";
    private static final Duration RETRIEVE_TIMEOUT = Duration.ofSeconds(15);

    @Value("${mallcoo.dify.base-url}")
    private String difyBaseUrl;

    @Value("${mallcoo.dify.api-key}")
    private String difyApiKey;

    private final WebClient.Builder webClientBuilder;
    private final QueryAuditRepository auditRepository;
    private final ObjectMapper objectMapper;

    /**
     * 检索 Dify 知识库中与查询内容相关的文档片段。
     *
     * @param datasetId   Dify 知识库 ID（来自 business_config.difyDatasetId）
     * @param query       检索查询词（通常是运营提问或当前 Thought 摘要）
     * @param businessTag 用于审计埋点
     * @param request     原始请求上下文
     * @return 文档片段列表（最多 5 条）；调用失败时返回空列表（详情见审计）
     */
    public List<DifyDocChunk> search(String datasetId, String query,
                                     String businessTag, ToolRequest request) {
        Instant start = Instant.now();
        List<DifyDocChunk> chunks = new ArrayList<>();
        String statusCode = STATUS_NO_DATA;
        String errorMessage = null;
        String rawRequest = buildRequestSnapshot(datasetId, query);

        try {
            WebClient client = webClientBuilder
                    .baseUrl(difyBaseUrl)
                    .defaultHeader(HttpHeaders.AUTHORIZATION, "Bearer " + difyApiKey)
                    .defaultHeader(HttpHeaders.CONTENT_TYPE, MediaType.APPLICATION_JSON_VALUE)
                    .build();

            Map<String, Object> retrievalModel = new LinkedHashMap<>();
            retrievalModel.put("search_method", "semantic_search");
            retrievalModel.put("reranking_enable", false);
            retrievalModel.put("reranking_mode", null);
            retrievalModel.put("reranking_model", Map.of(
                    "reranking_provider_name", "",
                    "reranking_model_name", ""
            ));
            retrievalModel.put("weights", null);
            retrievalModel.put("top_k", 5);
            // Dify 要求显式传 score_threshold_enabled，否则服务端 KeyError 500
            retrievalModel.put("score_threshold_enabled", true);
            retrievalModel.put("score_threshold", 0.5);

            Map<String, Object> body = Map.of(
                    "query", query != null ? query : "",
                    "retrieval_model", retrievalModel
            );

            // 不用 onErrorResume 吞掉异常：否则 response=null 时无法区分超时/鉴权失败/无数据
            JsonNode response = client.post()
                    .uri("/datasets/{datasetId}/retrieve", datasetId)
                    .bodyValue(body)
                    .retrieve()
                    .bodyToMono(JsonNode.class)
                    .timeout(RETRIEVE_TIMEOUT)
                    .block();

            if (response == null) {
                statusCode = STATUS_ERROR;
                errorMessage = "Dify 返回空响应";
            } else {
                chunks.addAll(parseChunks(response));
                statusCode = chunks.isEmpty() ? STATUS_NO_DATA : STATUS_SUCCESS;
            }

        } catch (Exception e) {
            Throwable root = rootCause(e);
            if (isTimeout(root) || isTimeout(e)) {
                statusCode = STATUS_TIMEOUT;
                errorMessage = "Dify 检索超时";
                log.warn("DifyDocQueryTool timeout dataset={}: {}", datasetId, e.getMessage());
            } else if (e instanceof WebClientResponseException wcre
                    || root instanceof WebClientResponseException) {
                WebClientResponseException httpErr = e instanceof WebClientResponseException w
                        ? w : (WebClientResponseException) root;
                statusCode = STATUS_ERROR;
                errorMessage = "Dify HTTP " + httpErr.getStatusCode().value()
                        + ": " + truncate(httpErr.getResponseBodyAsString(), 500);
                log.warn("DifyDocQueryTool HTTP error dataset={} status={}",
                        datasetId, httpErr.getStatusCode());
            } else {
                statusCode = STATUS_ERROR;
                errorMessage = root.getMessage() != null ? root.getMessage() : e.getMessage();
                log.error("DifyDocQueryTool error for dataset={}", datasetId, e);
            }
        }

        writeAudit(request, businessTag, chunks.size(),
                Duration.between(start, Instant.now()).toMillis(),
                statusCode, errorMessage, rawRequest);
        return chunks;
    }

    private static List<DifyDocChunk> parseChunks(JsonNode response) {
        List<DifyDocChunk> chunks = new ArrayList<>();
        JsonNode records = response.path("records");
        if (!records.isArray()) return chunks;
        records.forEach(record -> {
            JsonNode segment = record.path("segment");
            String content = segment.path("content").asText("");
            double score = record.path("score").asDouble(0);
            String docName = segment.path("document").path("name").asText("");
            if (!content.isBlank()) {
                chunks.add(new DifyDocChunk(docName, content, score));
            }
        });
        return chunks;
    }

    private String buildRequestSnapshot(String datasetId, String query) {
        try {
            Map<String, Object> snap = new LinkedHashMap<>();
            snap.put("datasetId", datasetId);
            snap.put("query", query);
            return objectMapper.writeValueAsString(snap);
        } catch (Exception e) {
            return null;
        }
    }

    private void writeAudit(ToolRequest req, String businessTag, int count, long durationMs,
                            String statusCode, String errorMessage, String requestParams) {
        try {
            QueryAudit audit = QueryAudit.builder()
                    .requestId(req != null ? req.getRequestId() : null)
                    .sessionId(req != null ? req.getSessionId() : null)
                    .channelId(req != null ? req.getChannelId() : null)
                    .operatorId(req != null ? req.getOperatorId() : null)
                    .operatorName(req != null ? req.getOperatorName() : null)
                    .mallId(req != null ? req.getMallId() : null)
                    .toolType(TOOL_TYPE)
                    .businessTag(businessTag)
                    .statusCode(statusCode)
                    .blockReason(STATUS_NO_DATA.equals(statusCode) ? "知识库未命中相关文档" : null)
                    .errorMessage(errorMessage)
                    .requestParams(requestParams)
                    .resultCount(count)
                    .durationMs(durationMs)
                    .createdAt(Instant.now())
                    .build();
            auditRepository.save(audit);
        } catch (Exception e) {
            log.warn("Failed to write audit for dify_doc", e);
        }
    }

    private static boolean isTimeout(Throwable t) {
        if (t == null) return false;
        if (t instanceof TimeoutException) return true;
        String name = t.getClass().getName();
        return name.contains("TimeoutException") || name.contains("ReadTimeout");
    }

    private static Throwable rootCause(Throwable t) {
        Throwable cur = t;
        while (cur.getCause() != null && cur.getCause() != cur) {
            cur = cur.getCause();
        }
        return cur;
    }

    private static String truncate(String text, int max) {
        if (text == null) return "";
        return text.length() <= max ? text : text.substring(0, max) + "...";
    }

    public record DifyDocChunk(String documentName, String content, double score) {}
}
