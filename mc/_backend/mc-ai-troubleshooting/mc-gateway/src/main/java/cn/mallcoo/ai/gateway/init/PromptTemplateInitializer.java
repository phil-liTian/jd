package cn.mallcoo.ai.gateway.init;

import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.core.io.ClassPathResource;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.util.LinkedHashMap;
import java.util.Map;

/**
 * 应用启动时将 classpath 提示词种子同步到 MongoDB mc_prompt_template（多模板）。
 * 每个模板独立走三分支逻辑：
 * <ol>
 *   <li>文档不存在 → 灌入 classpath 内容（customized=false）</li>
 *   <li>存在且 customized=false → 按 classpath 覆盖内容（重置锚点）</li>
 *   <li>存在且 customized=true → 跳过，保留运行时手动编辑</li>
 * </ol>
 * K8s 下 MongoDB 是运行时真相源，classpath 仅作种子与重置锚点；运营在页面编辑后
 * customized 置 true 即可避免下次启动被覆盖，PromptMiddleware 仍会加载最新内容。
 */
@Slf4j
@Component
@RequiredArgsConstructor
@Order(10)
public class PromptTemplateInitializer implements ApplicationRunner {

    /** templateKey → {classpath 资源, 描述}；新增内置模板在此登记 */
    public static final Map<String, TemplateSeed> SEEDS = seeds();

    public record TemplateSeed(String classpathResource, String description) {}

    private static Map<String, TemplateSeed> seeds() {
        Map<String, TemplateSeed> m = new LinkedHashMap<>();
        m.put(PromptTemplate.KEY_MASTER,
                new TemplateSeed("prompts/master_system_prompt.txt", "排障主 Agent 系统提示词"));
        m.put(PromptTemplate.KEY_TOOLS_GUIDE,
                new TemplateSeed("prompts/tools_guide_prompt.txt", "工具使用说明书（拼接在主提示词之后）"));
        return Map.copyOf(m);
    }

    private final PromptTemplateRepository promptTemplateRepository;

    @Override
    public void run(ApplicationArguments args) {
        SEEDS.forEach(this::syncTemplate);
    }

    private void syncTemplate(String templateKey, TemplateSeed seed) {
        try {
            String content = new ClassPathResource(seed.classpathResource())
                    .getContentAsString(StandardCharsets.UTF_8);

            PromptTemplate template = promptTemplateRepository.findByTemplateKey(templateKey)
                    .orElse(null);

            // customized=true：已被运行时手动编辑，跳过覆盖，保留运营改动（K8s 下 MongoDB 是运行时真相源）
            if (template != null && Boolean.TRUE.equals(template.getCustomized())) {
                log.info("PromptTemplateInitializer: skipped '{}' (customized=true, runtime edit preserved)",
                        templateKey);
                return;
            }

            if (template == null) {
                // 文档不存在：灌入 classpath 种子
                template = PromptTemplate.builder()
                        .templateKey(templateKey)
                        .description(seed.description())
                        .content(content)
                        .customized(false)
                        .updatedAt(Instant.now())
                        .build();
            } else {
                // customized=false：按 classpath 覆盖，保持 customized=false
                template.setContent(content);
                template.setCustomized(false);
                template.setUpdatedAt(Instant.now());
            }
            promptTemplateRepository.save(template);

            log.info("PromptTemplateInitializer: upserted '{}' ({} chars)",
                    templateKey, content.length());
        } catch (Exception e) {
            log.error("PromptTemplateInitializer failed for '{}', Agent will use classpath fallback: {}",
                    templateKey, e.getMessage(), e);
        }
    }
}
