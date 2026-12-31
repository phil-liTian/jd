package cn.mallcoo.ai.agent.classifier;

import cn.mallcoo.ai.agent.config.ModelProviderProperties;
import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpMethod;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 基于 LLM 的多意图业务标签分类器。
 * 对用户的初始问题做一次轻量非流式推理，返回按相关性排序的 businessTag 列表。
 * LLM 调用失败时自动降级为关键词匹配兜底，不影响主流程。
 *
 * 模型地址 + key 复用 {@link ModelProviderProperties} 的默认供应商配置，
 * 与主 Agent 走同一供应商，无需独立配置。
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class BusinessTagClassifier {

    private final BusinessConfigService configService;
    private final ObjectMapper objectMapper;
    private final ModelProviderProperties props;

    private final RestTemplate restTemplate = new RestTemplate();

    /**
     * 对用户初始问题做多意图分类，返回按相关性排序的 businessTag 列表。
     * 例如 "车场无法使用积分" → ["park", "crm"]
     */
    public List<String> classify(String question) {
        try {
            ModelProviderProperties.Provider provider = resolveProvider();
            if (provider == null) {
                log.warn("[TagClassifier] 无可用供应商，降级关键词匹配");
                return fallback(question);
            }

            List<BusinessConfig> configs = configService.getAllEnabled();
            if (configs.isEmpty()) return List.of("UNKNOWN");

            StringBuilder bizList = new StringBuilder();
            for (BusinessConfig cfg : configs) {
                bizList.append("- ").append(cfg.getBusinessCode())
                        .append(": ").append(cfg.getBusinessDescription()).append("\n");
            }

            String userPrompt = """
                    已知业务线：
                    %s
                    运营人员描述的问题：%s

                    请判断该问题直接涉及的业务线（用户明确描述的功能/模块），按相关性从高到低排序。
                    注意：仅返回问题直接表现所属的业务线，不要因功能依赖关系扩散到上下游业务。
                    例如"车场无法缴费"→["park"]，不应因缴费涉及支付/用户身份而加入 pay/user_center；
                         "用积分抵扣停车费失败"→["park","crm"]（同时直接涉及停车和积分两个业务）。
                    跨业务串联排查由排障 Agent 在推理时按需决定，不在本阶段输出。
                    返回 JSON 数组，只包含已知业务线 code。无法判断时返回 ["UNKNOWN"]。
                    只返回 JSON 数组，不要其他内容。
                    """.formatted(bizList, question);

            // model-name spec 格式 "provider:modelName"，分类请求只用 modelName 部分
            String modelName = extractModelName(props.getModelName());

            Map<String, Object> body = Map.of(
                    "model", modelName,
                    "messages", List.of(Map.of("role", "user", "content", userPrompt)),
                    "stream", false,
                    "temperature", 0
            );

            HttpHeaders headers = new HttpHeaders();
            headers.setBearerAuth(provider.getApiKey());
            headers.setContentType(MediaType.APPLICATION_JSON);

            String endpoint = provider.getBaseUrl().endsWith("/")
                    ? provider.getBaseUrl() + "chat/completions"
                    : provider.getBaseUrl() + "/chat/completions";

            ResponseEntity<JsonNode> resp = restTemplate.exchange(
                    endpoint, HttpMethod.POST, new HttpEntity<>(body, headers), JsonNode.class);

            String content = resp.getBody()
                    .path("choices").get(0)
                    .path("message").path("content").asText().trim();

            JsonNode arr = objectMapper.readTree(content);
            List<String> tags = new ArrayList<>();
            for (JsonNode node : arr) {
                String tag = node.asText();
                if (!tag.isBlank()) tags.add(tag);
            }

            if (tags.isEmpty()) return List.of("UNKNOWN");
            log.info("[TagClassifier] '{}' → {}", question, tags);
            return tags;

        } catch (Exception e) {
            log.warn("[TagClassifier] LLM classify failed, fallback to keyword matching: {}", e.getMessage());
            return fallback(question);
        }
    }

    /** 取默认供应商；spec 无前缀或对应 provider 不存在时由 defaultProvider 兜底。 */
    private ModelProviderProperties.Provider resolveProvider() {
        String spec = props.getModelName();
        if (spec != null && spec.contains(":")) {
            String code = spec.substring(0, spec.indexOf(':'));
            ModelProviderProperties.Provider p = props.findByCode(code);
            if (p != null) return p;
        }
        return props.defaultProvider();
    }

    /** 从 "provider:modelName" spec 中取 modelName 部分；无前缀则原样返回。 */
    private String extractModelName(String spec) {
        if (spec == null) return "";
        int colon = spec.indexOf(':');
        return colon >= 0 ? spec.substring(colon + 1) : spec;
    }

    private List<String> fallback(String question) {
        List<String> fallback = configService.detectBusinessTags(question);
        return fallback.isEmpty() ? List.of("UNKNOWN") : fallback;
    }
}
