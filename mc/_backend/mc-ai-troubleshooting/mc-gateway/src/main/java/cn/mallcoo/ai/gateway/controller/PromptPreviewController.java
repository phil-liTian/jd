package cn.mallcoo.ai.gateway.controller;

import cn.mallcoo.ai.agent.hook.PromptMiddleware;
import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * 提示词调试台预览接口。
 * 复用 {@link PromptMiddleware#assemble} 的组装逻辑，把最终喂给 LLM 的系统提示词
 * 按段拆开返回，供调试页左侧编辑、右侧预览合成结果。
 *
 * <p>businessRulesMd 注入的是用户消息记忆层（MasterAgent.loadMemoryContext），
 * 不属于系统提示词，单独分段展示原文，不混入 finalPrompt。
 */
@RestController
@RequestMapping("/api/system/prompt/preview")
@RequiredArgsConstructor
public class PromptPreviewController {

    private final PromptMiddleware promptMiddleware;
    private final PromptTemplateRepository promptTemplateRepository;
    private final BusinessConfigService businessConfigService;
    private final BusinessPluginService businessPluginService;

    @GetMapping
    public ResponseEntity<Map<String, Object>> preview(
            @RequestParam(name = "businessTags", required = false) String businessTagsCsv) {

        List<String> tags = parseTags(businessTagsCsv);
        PromptMiddleware.PromptAssembly assembly = promptMiddleware.assemble(tags, "");

        Map<String, Object> body = new LinkedHashMap<>();
        body.put("master", templateMeta(PromptTemplate.KEY_MASTER));
        body.put("toolsGuide", templateMeta(PromptTemplate.KEY_TOOLS_GUIDE));
        body.put("currentTimeSection", assembly.currentTimeSection());
        body.put("mergedSuffix", assembly.mergedSuffix());
        body.put("enabledSourcesSection", assembly.enabledSourcesSection());
        body.put("pluginSection", assembly.pluginSection());
        body.put("businesses", buildBusinessSections(tags));
        body.put("finalPrompt", assembly.finalPrompt());
        body.put("finalChars", assembly.finalPrompt().length());
        body.put("suffixOverBudget", PromptMiddleware.isSuffixOverBudget(assembly.mergedSuffix()));
        return ResponseEntity.ok(body);
    }

    // ---- 内部实现 ----

    private static List<String> parseTags(String csv) {
        if (csv == null || csv.isBlank()) return List.of();
        return Arrays.stream(csv.split(","))
                .map(String::trim)
                .filter(s -> !s.isEmpty())
                .toList();
    }

    /** 模板内容 + customized 标志（前端据此显示「已自定义」并决定是否允许恢复默认） */
    private Map<String, Object> templateMeta(String key) {
        Map<String, Object> m = new LinkedHashMap<>();
        PromptTemplate t = promptTemplateRepository.findByTemplateKey(key).orElse(null);
        m.put("key", key);
        m.put("content", t != null && t.getContent() != null ? t.getContent() : "");
        m.put("customized", t != null && Boolean.TRUE.equals(t.getCustomized()));
        return m;
    }

    /** 各业务可编辑段：suffix + 规则文档 + 启用源 + 插件清单 */
    private List<Map<String, Object>> buildBusinessSections(List<String> tags) {
        List<Map<String, Object>> list = new ArrayList<>();
        for (String tag : tags) {
            BusinessConfig c = businessConfigService.getByCode(tag).orElse(null);
            if (c == null) continue;
            Map<String, Object> m = new LinkedHashMap<>();
            m.put("businessCode", c.getBusinessCode());
            m.put("businessName", c.getBusinessName() != null ? c.getBusinessName() : c.getBusinessCode());
            m.put("systemPromptSuffix", c.getPromptOverrides() != null
                    && c.getPromptOverrides().getSystemPromptSuffix() != null
                    ? c.getPromptOverrides().getSystemPromptSuffix() : "");
            m.put("businessRulesMd", c.getBusinessRulesMd() != null ? c.getBusinessRulesMd() : "");
            m.put("enabledSources", enabledSources(c, true));
            m.put("disabledSources", enabledSources(c, false));
            m.put("plugins", businessPluginService.findByBusinessTag(tag).stream()
                    .map(p -> {
                        Map<String, Object> pm = new LinkedHashMap<>();
                        pm.put("pluginCode", p.getPluginCode());
                        pm.put("pluginName", p.getPluginName());
                        pm.put("description", p.getDescription());
                        return pm;
                    })
                    .toList());
            list.add(m);
        }
        return list;
    }

    private static List<String> enabledSources(BusinessConfig c, boolean wantEnabled) {
        Map<String, Boolean> states = new LinkedHashMap<>();
        states.put("biz_log", c.getBizLogConfig() != null
                && Boolean.TRUE.equals(c.getBizLogConfig().getEnabled()));
        states.put("trace", c.getTraceConfig() != null
                && Boolean.TRUE.equals(c.getTraceConfig().getEnabled()));
        states.put("central_log", c.getCentralLogConfig() != null
                && Boolean.TRUE.equals(c.getCentralLogConfig().getEnabled()));
        states.put("operate_log", c.getOperateLogConfig() != null
                && Boolean.TRUE.equals(c.getOperateLogConfig().getEnabled()));
        return states.entrySet().stream()
                .filter(e -> e.getValue() == wantEnabled)
                .map(Map.Entry::getKey)
                .toList();
    }
}
