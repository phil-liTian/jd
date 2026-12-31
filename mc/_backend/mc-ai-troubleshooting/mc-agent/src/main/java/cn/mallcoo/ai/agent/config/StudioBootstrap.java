package cn.mallcoo.ai.agent.config;

import io.agentscope.core.studio.StudioManager;
import io.agentscope.core.studio.StudioMessageHook;
import lombok.extern.slf4j.Slf4j;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.boot.context.properties.EnableConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * AgentScope Studio 初始化入口。
 *
 * 受 mallcoo.studio.enabled=true 开关控制：仅开启时才建连并注册 run，
 * 否则整个配置类不生效，masterAgent 也不会挂载 StudioMessageHook。
 *
 * 两阶段建连（不可合并）：
 *   1. initialize() —— 与 Studio 建立 WebSocket 连接
 *   2. registerRun() —— 上报 project/run 元数据，仪表盘侧栏才会出现项目条目
 */
@Slf4j
@Configuration
@EnableConfigurationProperties(StudioProperties.class)
public class StudioBootstrap {

    private final StudioProperties props;

    public StudioBootstrap(StudioProperties props) {
        this.props = props;
    }

    /**
     * 建连 + 注册 run，并暴露 StudioMessageHook 供 AgentAutoConfiguration 挂载到 ReActAgent。
     * block() 在应用启动阶段同步等待，连接失败会中断启动（属期望行为，便于尽早暴露配置问题）。
     */
    @Bean
    @ConditionalOnProperty(prefix = "mallcoo.studio", name = "enabled", havingValue = "true")
    public StudioMessageHook studioMessageHook() {
        StudioManager.init()
                .studioUrl(props.getUrl())
                .project(props.getProject())
                .runName(props.getRunName())
                .maxRetries(props.getMaxRetries())
                .initialize()
                .block();
        // initialize() 只建连；必须再调 registerRun()，仪表盘侧栏才会有项目条目
        StudioManager.getClient().registerRun().block();
        log.info("Studio 已连接并注册 run，url={} project={}", props.getUrl(), props.getProject());
        return new StudioMessageHook(StudioManager.getClient());
    }
}