package cn.mallcoo.ai.agent;

import cn.mallcoo.ai.agent.config.ModelProviderProperties;
import cn.mallcoo.ai.agent.config.MpSessionOverrideProperties;
import cn.mallcoo.ai.agent.hook.PromptMiddleware;
import cn.mallcoo.ai.agent.hook.TroubleshootingHook;
import cn.mallcoo.ai.agent.tools.DataSourceTools;
import cn.mallcoo.ai.config.service.SystemSettingService;
import io.agentscope.core.ReActAgent;
import io.agentscope.core.model.*;
import io.agentscope.core.studio.StudioMessageHook;
import io.agentscope.core.tool.Toolkit;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.ObjectProvider;
import org.springframework.boot.autoconfigure.AutoConfiguration;
import org.springframework.boot.context.properties.EnableConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.core.io.ClassPathResource;

import java.nio.charset.StandardCharsets;

/**
 * AgentScope 模型与 Agent 的 Spring 自动配置。
 *
 * 所有供应商统一按 OpenAI-compatible 协议接入，地址 + key + 模型列表由
 * {@link ModelProviderProperties}（application.yml 的 mallcoo.agent.providers）驱动。
 *
 * 模型规格格式（modelSpec）：
 *   "providerCode:modelName" → 从配置查 providerCode 对应的 baseUrl/apiKey，构建 OpenAIChatModel
 *   无前缀                   → 用默认供应商，整串作为 modelName
 */
@Slf4j
@AutoConfiguration
@ComponentScan("cn.mallcoo.ai.agent")
@EnableConfigurationProperties({ModelProviderProperties.class, MpSessionOverrideProperties.class})
public class AgentAutoConfiguration {

    private final ModelProviderProperties props;
    private final SystemSettingService systemSettingService;
    /** Studio 可视化 Hook，mallcoo.studio.enabled=false 时该 bean 不存在，getIfAvailable() 返回 null */
    private final ObjectProvider<StudioMessageHook> studioHookProvider;

    public AgentAutoConfiguration(ModelProviderProperties props,
                                  SystemSettingService systemSettingService,
                                  ObjectProvider<StudioMessageHook> studioHookProvider) {
        this.props = props;
        this.systemSettingService = systemSettingService;
        this.studioHookProvider = studioHookProvider;
    }

    /** 默认 ChatModel bean，供 ParallelQueryDispatcher 的 LLM 数据清洗使用。 */
    @Bean
    public Model defaultChatModel() {
        return createModel(props.getModelName());
    }

    @Bean
    public Toolkit troubleshootingToolkit(DataSourceTools dataSourceTools) {
        Toolkit toolkit = new Toolkit();
        toolkit.registerTool(dataSourceTools);
        return toolkit;
    }

    @Bean
    public ReActAgent masterReActAgent(Toolkit toolkit,
                                       TroubleshootingHook hook,
                                       PromptMiddleware promptMiddleware) {
        Model model = createModel(props.getModelName());
        return buildAgent(model, toolkit, hook, promptMiddleware);
    }

    /**
     * 根据 overrideModelSpec 创建独立的 ReActAgent（模型切换时使用）。
     * overrideModelSpec 为空时退化为默认 model-name spec。
     */
    public ReActAgent createReActAgent(Toolkit toolkit, TroubleshootingHook hook,
                                        PromptMiddleware promptMiddleware,
                                        String overrideModelSpec) {
        String spec = (overrideModelSpec != null && !overrideModelSpec.isBlank())
                ? overrideModelSpec : props.getModelName();
        Model model = createModel(spec);
        return buildAgent(model, toolkit, hook, promptMiddleware);
    }

    /**
     * 按 "providerCode:modelName" 格式创建 OpenAI-compatible ChatModel。
     * 不带前缀时用默认供应商，整串作为 modelName。
     */
    public Model createModel(String modelSpec) {
        // modelSpec 为空时优先用系统设置中的运行时默认模型，再退回 yml 静态配置
        if (modelSpec == null || modelSpec.isBlank()) {
            String dyn = systemSettingService.get().getDefaultModel();
            modelSpec = (dyn != null && !dyn.isBlank()) ? dyn : props.getModelName();
        }

        String providerCode;
        String modelName;
        int colon = modelSpec.indexOf(':');
        if (colon > 0) {
            providerCode = modelSpec.substring(0, colon);
            modelName = modelSpec.substring(colon + 1);
        } else {
            providerCode = null;
            modelName = modelSpec;
        }

        ModelProviderProperties.Provider provider = providerCode != null
                ? props.findByCode(providerCode)
                : null;
        if (provider == null) {
            provider = props.defaultProvider();
            log.debug("providerCode='{}' 未配置或无前缀，使用默认供应商 '{}'",
                    providerCode, provider == null ? null : provider.getCode());
        }
        if (provider == null) {
            throw new IllegalStateException("mallcoo.agent.providers 未配置任何供应商");
        }
        return openAiCompatible(provider.getApiKey(), provider.getBaseUrl(), modelName);
    }

    private OpenAIChatModel openAiCompatible(String key, String url, String name) {
        // AgentScope 2.0.0-RC3 的 OpenAIChatModel.Builder 无 temperature 方法，
        // temperature 通过 GenerateOptions 注入（build() 时与 builder 字段合并，temperature 字段由 defaultOptions 兜底）
        Double t = systemSettingService.get().getTemperature();
        var b = OpenAIChatModel.builder()
                .apiKey(key)
                .baseUrl(url)
                .modelName(name)
                .stream(true);
        if (t != null) {
            b.generateOptions(GenerateOptions.builder().temperature(t).build());
        }
        return b.build();
    }

    private ReActAgent buildAgent(Model model, Toolkit toolkit,
                                   TroubleshootingHook hook, PromptMiddleware promptMiddleware) {
        // maxIters 从系统设置动态读取，运行时改 Mongo 即生效（需重建 agent，仅新会话感知）
        int maxIters = systemSettingService.get().getMaxLoopRounds();
        var builder = ReActAgent.builder()
                .name("MasterAgent")
                .sysPrompt(loadSystemPrompt())
                .model(model)
                .toolkit(toolkit)
                .maxIters(maxIters)
                .middleware(hook)
                .middleware(promptMiddleware);
        // Studio 开启时挂载 StudioMessageHook（旧式 Hook 接口，走 .hook()），把消息/事件实时上报仪表盘
        StudioMessageHook studioHook = studioHookProvider.getIfAvailable();
        if (studioHook != null) {
            builder.hook(studioHook);
        }
        return builder.build();
    }

    private String loadSystemPrompt() {
        try {
            return new ClassPathResource("prompts/master_system_prompt.txt")
                    .getContentAsString(StandardCharsets.UTF_8);
        } catch (Exception e) {
            return "你是购物中心运营排障 AI 助手。";
        }
    }
}
