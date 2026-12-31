package cn.mallcoo.ai.agent.hook;

import cn.mallcoo.ai.agent.model.TroubleshootingContext;
import cn.mallcoo.ai.config.service.BusinessConfigService;
import cn.mallcoo.ai.config.service.BusinessPluginService;
import cn.mallcoo.ai.storage.document.BusinessConfig;
import cn.mallcoo.ai.storage.document.BusinessPlugin;
import cn.mallcoo.ai.storage.document.PromptTemplate;
import cn.mallcoo.ai.storage.repository.PromptTemplateRepository;
import io.agentscope.core.agent.Agent;
import io.agentscope.core.agent.RuntimeContext;
import io.agentscope.core.middleware.MiddlewareBase;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import reactor.core.publisher.Mono;

import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.TextStyle;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

/**
 * 系统提示词 Middleware。
 * 组装顺序（{@link #assemble}，调试台预览接口复用同一逻辑）：
 * 1. 从 MongoDB mc_prompt_template 加载基础提示词（master_system_default）
 * 2. 将 {prompt_suffix} 占位符替换为各业务的 promptOverrides.systemPromptSuffix（mc_business_config）
 * 3. 注入当前上海时间节（相对时间解析的参照，全链路唯一时间来源）
 * 4. 追加工具使用说明书（tools_guide_default，可页面编辑；@Tool 描述只留机械契约）
 * 5. 追加当前业务实际启用的标准数据源清单
 * 6. 追加业务专有插件描述（mc_business_plugin 按 businessTag 查询）
 */
@Slf4j
@Component
public class PromptMiddleware implements MiddlewareBase {

    /** 多业务合并后的 systemPromptSuffix 建议上限（汉字/字符同计）；仅告警不截断 */
    public static final int SUFFIX_WARN_CHARS = 3000;

    private static final ZoneId SH_ZONE = ZoneId.of("Asia/Shanghai");
    private static final DateTimeFormatter TIME_FMT =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    public static boolean isSuffixOverBudget(String mergedSuffixes) {
        return mergedSuffixes != null && mergedSuffixes.length() > SUFFIX_WARN_CHARS;
    }

    @Autowired
    private PromptTemplateRepository promptTemplateRepository;

    @Autowired
    private BusinessConfigService businessConfigService;

    @Autowired
    private BusinessPluginService businessPluginService;

    /** 组装结果分段快照，调试台预览接口按段展示 */
    public record PromptAssembly(
            String basePrompt,
            String mergedSuffix,
            String currentTimeSection,
            String toolsGuide,
            String enabledSourcesSection,
            String pluginSection,
            String finalPrompt) {}

    // ---- 公共接口 ----

    @Override
    public Mono<String> onSystemPrompt(Agent agent, RuntimeContext ctx, String currentPrompt) {
        return Mono.fromCallable(() -> {
            TroubleshootingContext tc = ctx != null ? ctx.get(TroubleshootingContext.class) : null;
            List<String> businessTags = tc != null ? tc.getBusinessTags() : null;
            log.info("[PromptMiddleware] onSystemPrompt triggered, businessTags={}, mallId={}",
                    businessTags, tc != null ? tc.getMallId() : null);
            PromptAssembly assembly = assemble(businessTags, currentPrompt);
            log.info("[PromptMiddleware] businessTags={} finalPrompt:\n{}",
                    businessTags, assembly.finalPrompt());
            return assembly.finalPrompt();
        });
    }

    /**
     * 组装完整系统提示词。businessTags 为空时仍注入当前时间与工具说明书，
     * 仅跳过业务相关段（suffix/启用源/插件）。
     *
     * @param businessTags     本次会话涉及的业务标签，可为 null/空
     * @param fallbackBasePrompt Mongo 加载失败时的兜底基础提示词（Agent 场景传 classpath 内容）
     */
    public PromptAssembly assemble(List<String> businessTags, String fallbackBasePrompt) {
        String basePrompt = loadTemplate(PromptTemplate.KEY_MASTER, fallbackBasePrompt);
        String toolsGuide = loadTemplate(PromptTemplate.KEY_TOOLS_GUIDE, "");
        String timeSection = buildCurrentTimeSection();

        boolean hasTags = businessTags != null && !businessTags.isEmpty();
        String mergedSuffix = hasTags ? buildMergedSuffix(businessTags) : "";
        if (isSuffixOverBudget(mergedSuffix)) {
            log.warn("[PromptMiddleware] 业务专属 suffix 合计超预算: len={}, warnLimit={}, businessTags={}",
                    mergedSuffix.length(), SUFFIX_WARN_CHARS, businessTags);
        }
        String sourcesSection = hasTags ? buildEnabledSourcesSection(businessTags) : "";
        String pluginSection = hasTags ? buildPluginSection(businessTags) : "";

        String finalPrompt = basePrompt.replace("{prompt_suffix}", mergedSuffix)
                + timeSection
                + (toolsGuide.isBlank() ? "" : "\n\n" + toolsGuide)
                + sourcesSection
                + pluginSection;
        return new PromptAssembly(basePrompt, mergedSuffix, timeSection, toolsGuide,
                sourcesSection, pluginSection, finalPrompt);
    }

    // ---- 内部实现 ----

    /** 从 Mongo 加载模板内容；缺失/异常回退 fallback（主模板兜底 classpath，tools_guide 兜底空串） */
    private String loadTemplate(String templateKey, String fallback) {
        try {
            return promptTemplateRepository.findByTemplateKey(templateKey)
                    .map(PromptTemplate::getContent)
                    .filter(c -> c != null && !c.isBlank())
                    .orElse(fallback);
        } catch (Exception e) {
            log.warn("Failed to load prompt '{}' from MongoDB, using fallback: {}",
                    templateKey, e.getMessage());
            return fallback;
        }
    }

    /**
     * 当前上海时间节：主提示词的相对时间解析（今天/昨天/N分钟前）依赖此参照，
     * 模型自身没有可靠的"今天"概念，禁止删除本节。
     */
    private String buildCurrentTimeSection() {
        ZonedDateTime now = ZonedDateTime.now(SH_ZONE);
        String weekday = now.getDayOfWeek().getDisplayName(TextStyle.FULL, Locale.SIMPLIFIED_CHINESE);
        return "\n\n## 当前时间\n当前时间：" + now.format(TIME_FMT)
                + "（上海时区，" + weekday + "）。解析用户口述的相对时间（今天/昨天/N分钟前/下午1点等）时，"
                + "一律以本节时间为参照，禁止使用你自身认知中的日期。\n";
    }

    /** 各业务 promptOverrides.systemPromptSuffix 合并（替换 {prompt_suffix} 占位符） */
    private String buildMergedSuffix(List<String> businessTags) {
        StringBuilder suffixes = new StringBuilder();
        for (String tag : businessTags) {
            businessConfigService.getByCode(tag)
                    .map(BusinessConfig::getPromptOverrides)
                    .map(BusinessConfig.PromptOverrides::getSystemPromptSuffix)
                    .filter(s -> s != null && !s.isBlank())
                    .ifPresent(suffix -> {
                        String bizName = businessConfigService.getByCode(tag)
                                .map(BusinessConfig::getBusinessName).orElse(tag);
                        suffixes.append("\n## [").append(bizName).append("] 业务专属说明\n")
                                .append(suffix).append("\n");
                    });
        }
        return suffixes.toString();
    }

    /**
     * 按 businessTag 读取各标准插件 enabled 状态，生成"当前业务实际启用的标准数据源"清单。
     * 让 LLM 只选择已启用的源，避免调用未启用的源被 dispatch 拦截（浪费一轮 ReAct）。
     */
    private String buildEnabledSourcesSection(List<String> businessTags) {
        StringBuilder sb = new StringBuilder(
                "\n\n## 当前业务实际启用的标准数据源（以本节为准，未启用的源调用会被拦截，请勿选择）\n");
        for (String tag : businessTags) {
            BusinessConfig c = businessConfigService.getByCode(tag).orElse(null);
            if (c == null) continue;
            String bizName = c.getBusinessName() != null ? c.getBusinessName() : tag;
            List<String> enabledSrcs = new ArrayList<>();
            List<String> disabledSrcs = new ArrayList<>();
            if (c.getBizLogConfig() != null && Boolean.TRUE.equals(c.getBizLogConfig().getEnabled())) {
                enabledSrcs.add("biz_log");
            } else { disabledSrcs.add("biz_log"); }
            if (c.getTraceConfig() != null && Boolean.TRUE.equals(c.getTraceConfig().getEnabled())) {
                enabledSrcs.add("trace");
            } else { disabledSrcs.add("trace"); }
            if (c.getCentralLogConfig() != null && Boolean.TRUE.equals(c.getCentralLogConfig().getEnabled())) {
                enabledSrcs.add("central_log");
            } else { disabledSrcs.add("central_log"); }
            if (c.getOperateLogConfig() != null && Boolean.TRUE.equals(c.getOperateLogConfig().getEnabled())) {
                enabledSrcs.add("operate_log");
            } else { disabledSrcs.add("operate_log"); }
            sb.append("### [").append(bizName).append("]\n");
            sb.append("  已启用（可调用）：")
                    .append(enabledSrcs.isEmpty() ? "无" : String.join("、", enabledSrcs)).append("\n");
            sb.append("  未启用（请勿调用）：")
                    .append(disabledSrcs.isEmpty() ? "无" : String.join("、", disabledSrcs)).append("\n");
        }
        return sb.toString();
    }

    /** 业务专有插件描述段：LLM 据此以 plugin:<pluginCode> 格式按需调用 */
    private String buildPluginSection(List<String> businessTags) {
        StringBuilder pluginSection = new StringBuilder();
        for (String tag : businessTags) {
            List<BusinessPlugin> plugins = businessPluginService.findByBusinessTag(tag);
            if (plugins.isEmpty()) continue;

            String bizName = businessConfigService.getByCode(tag)
                    .map(BusinessConfig::getBusinessName).orElse(tag);
            pluginSection.append("\n\n## 当前业务可用专有插件（").append(bizName).append("）\n");
            pluginSection.append("在 query_data_sources 的 sources 列表中以 plugin:<pluginCode> 格式调用：\n");
            for (BusinessPlugin p : plugins) {
                pluginSection.append("  - plugin:").append(p.getPluginCode())
                        .append("  「").append(p.getPluginName()).append("」")
                        .append("：").append(p.getDescription());
                if (p.getParams() != null && !p.getParams().isEmpty()) {
                    List<String> hints = p.getParams().stream()
                            .map(spec -> spec.getName()
                                    + (spec.isRequired() ? "（必填，" : "（可选，")
                                    + spec.getDescription() + "）")
                            .toList();
                    pluginSection.append("（需通过 sourceParams[\"plugin:").append(p.getPluginCode())
                            .append("\"] 传入: ")
                            .append(String.join("、", hints)).append("）");
                }
                if (p.usesTimeWindow()) {
                    pluginSection.append("【按时间窗口查询：必须用用户提供的时间传顶层 timeStart/timeEnd，")
                            .append("禁止猜测；系统会在用户窗口两端各扩展 30 分钟后注入插件】");
                }
                pluginSection.append("\n");
            }
        }
        return pluginSection.toString();
    }
}
