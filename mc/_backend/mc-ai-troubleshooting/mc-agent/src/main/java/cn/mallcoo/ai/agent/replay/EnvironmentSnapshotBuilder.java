package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import cn.mallcoo.ai.storage.replay.BusinessConfigSnapshot;
import cn.mallcoo.ai.storage.replay.EnvironmentSnapshot;
import cn.mallcoo.ai.storage.replay.PluginSnapshot;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.time.Instant;
import java.util.ArrayList;
import java.util.HexFormat;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Component
@RequiredArgsConstructor
public class EnvironmentSnapshotBuilder {

    private static final String TEMPLATE_KEY = "master_system_default";

    private final PromptTemplateRepository promptTemplateRepository;
    private final BusinessConfigService businessConfigService;
    private final BusinessPluginService businessPluginService;

    public EnvironmentSnapshot build(List<String> businessTags, String promptSuffixMerged) {
        String basePrompt = promptTemplateRepository.findByTemplateKey(TEMPLATE_KEY)
                .map(t -> t.getContent())
                .orElse("");
        String suffix = promptSuffixMerged != null ? promptSuffixMerged : "";
        String finalPrompt = basePrompt.replace("{prompt_suffix}", suffix);
        Map<String, BusinessConfigSnapshot> configs = new LinkedHashMap<>();
        if (businessTags != null) {
            for (String tag : businessTags) {
                businessConfigService.getByCode(tag).ifPresent(c -> configs.put(tag, toSnapshot(c, tag)));
            }
        }
        return EnvironmentSnapshot.builder()
                .promptTemplateKey(TEMPLATE_KEY)
                .promptContent(finalPrompt)
                .promptContentHash(sha256(finalPrompt))
                .businessConfigHash(sha256(configs.toString()))
                .businessConfigs(configs)
                .capturedAt(Instant.now())
                .build();
    }

    private BusinessConfigSnapshot toSnapshot(BusinessConfig c, String tag) {
        List<String> enabled = new ArrayList<>();
        if (c.getBizLogConfig() != null && Boolean.TRUE.equals(c.getBizLogConfig().getEnabled())) {
            enabled.add("biz_log");
        }
        if (c.getTraceConfig() != null && Boolean.TRUE.equals(c.getTraceConfig().getEnabled())) {
            enabled.add("trace");
        }
        if (c.getCentralLogConfig() != null && Boolean.TRUE.equals(c.getCentralLogConfig().getEnabled())) {
            enabled.add("central_log");
        }
        if (c.getOperateLogConfig() != null && Boolean.TRUE.equals(c.getOperateLogConfig().getEnabled())) {
            enabled.add("operate_log");
        }
        List<PluginSnapshot> plugins = businessPluginService.findByBusinessTag(tag).stream()
                .map(this::toPluginSnapshot)
                .toList();
        return BusinessConfigSnapshot.builder()
                .businessCode(tag)
                .businessName(c.getBusinessName())
                .enabledSources(enabled)
                .plugins(plugins)
                .build();
    }

    private PluginSnapshot toPluginSnapshot(BusinessPlugin p) {
        return PluginSnapshot.builder()
                .pluginCode(p.getPluginCode())
                .pluginName(p.getPluginName())
                .description(p.getDescription())
                .build();
    }

    private static String sha256(String input) {
        if (input == null) {
            return "";
        }
        try {
            byte[] hash = MessageDigest.getInstance("SHA-256")
                    .digest(input.getBytes(StandardCharsets.UTF_8));
            return HexFormat.of().formatHex(hash);
        } catch (Exception e) {
            return "";
        }
    }
}
