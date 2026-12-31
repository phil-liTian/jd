package cn.mallcoo.ai.agent.config;

import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;

/**
 * AgentScope Studio 可视化仪表盘接入配置。
 *
 * 受 enabled 开关控制（默认关闭），仅在开发/联调环境开启，避免生产依赖外部仪表盘。
 * 注：不在此处加 @Component，由 StudioBootstrap 的 @EnableConfigurationProperties 统一注册，
 * 避免重复 bean。
 */
@ConfigurationProperties(prefix = "mallcoo.studio")
@Data
public class StudioProperties {

    /** 总开关：true 时才建连并注册 run，默认关闭 */
    private boolean enabled = false;

    /** Studio 服务地址，如http://localhost:3000 */
    private String url;

    /** 项目名，仪表盘侧栏分组展示 */
    private String project = "mc-ai-troubleshooting";

    /** run 名称，留空则由 Studio 侧生成 */
    private String runName;

    /** 建连失败重试次数 */
    private int maxRetries = 3;
}