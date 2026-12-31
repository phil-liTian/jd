package cn.mallcoo.ai.agent.config;

import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;

import java.util.ArrayList;
import java.util.List;

/**
 * 模型供应商配置。
 * 所有供应商统一按 OpenAI-compatible 协议接入，地址 + key + 模型列表均在 application.yml 的
 * mallcoo.agent.providers 下配置。无 SDK 专属分支，新增供应商只需加一条 yml 配置。
 *
 * 注：不在此处加 @Component，由 AgentAutoConfiguration 的 @EnableConfigurationProperties 统一注册，
 * 避免重复 bean。
 */
@ConfigurationProperties(prefix = "mallcoo.agent")
@Data
public class ModelProviderProperties {

    /** 默认模型 spec，格式 providerCode:modelName，前端未传时兜底使用。 */
    private String modelName;

    private List<Provider> providers = new ArrayList<>();

    @Data
    public static class Provider {
        private String code;
        private String name;
        private String baseUrl;
        private String apiKey = "";
        private List<String> models = new ArrayList<>();
    }

    /** 按 code 查供应商；找不到返回 null。 */
    public Provider findByCode(String code) {
        if (code == null) return null;
        return providers.stream()
                .filter(p -> code.equals(p.getCode()))
                .findFirst()
                .orElse(null);
    }

    /**
     * 默认供应商：从 model-name spec 解析 providerCode 取对应项；
     * spec 无前缀或对应 provider 不存在时，退化为列表第一项；列表空返回 null。
     */
    public Provider defaultProvider() {
        if (providers.isEmpty()) return null;
        if (modelName != null && modelName.contains(":")) {
            String code = modelName.substring(0, modelName.indexOf(':'));
            Provider p = findByCode(code);
            if (p != null) return p;
        }
        return providers.get(0);
    }
}
