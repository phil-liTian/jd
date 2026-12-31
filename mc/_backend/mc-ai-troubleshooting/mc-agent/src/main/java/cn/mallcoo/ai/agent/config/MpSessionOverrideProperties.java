package cn.mallcoo.ai.agent.config;

import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;

/**
 * 工具层 mp_session 覆盖配置。
 *
 * <p>用途：调试/特殊场景下，工具与插件调用外部业务 API 时统一使用固定 mp_session，
 * 而非后台鉴权解析出的运营人 mp_session。鉴权身份（LoginInterceptor / CurrentUserResolver）
 * 不受影响，仅覆盖流向工具层的 mp_session。
 *
 * <p>取值规则（见 {@link cn.mallcoo.ai.agent.tools.MpSessionResolver}）：
 * <ul>
 *   <li>override 非空且非 {@code @..@} 占位符 → 用固定值覆盖</li>
 *   <li>override 为空/占位符 → 回退到 session 级运营人 mp_session（当前设计）</li>
 * </ul>
 *
 * <p>注：不在此处加 @Component，由 {@code AgentAutoConfiguration} 的
 * {@code @EnableConfigurationProperties} 统一注册，避免重复 bean。
 */
@ConfigurationProperties(prefix = "mallcoo.tools.mp-session")
@Data
public class MpSessionOverrideProperties {

    /** 固定 mp_session 覆盖值；空/占位符时回退到 session 级运营人 mp_session */
    private String override;
}
