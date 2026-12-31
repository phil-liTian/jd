package cn.mallcoo.ai.agent.tools;

import cn.mallcoo.ai.agent.config.MpSessionOverrideProperties;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Component;

/**
 * mp_session 解析组件：工具/插件调用外部业务 API 时统一在此决定用哪个 mp_session。
 *
 * <p>取值规则：
 * <ul>
 *   <li>配置 {@code mallcoo.tools.mp-session.override} 为有效值（非空、非 {@code @..@} 占位符）
 *       → 用该固定值覆盖，工具/插件以固定账号身份访问下游业务 API</li>
 *   <li>否则 → 原样返回 session 级运营人 mp_session（当前默认设计）</li>
 * </ul>
 *
 * <p>仅覆盖流向工具层的 mp_session，不污染 TroubleshootingSession / 鉴权链路。
 * 调用点集中在 {@link DataSourceTools}（query_data_sources / check_server_health），
 * 下游 dispatcher 与各工具 buildClient 零改动。
 */
@Component
@RequiredArgsConstructor
public class MpSessionResolver {

    private final MpSessionOverrideProperties properties;

    /**
     * 解析工具/插件应使用的 mp_session。
     *
     * @param sessionMpSession 从 TroubleshootingContext 取出的运营人 mp_session（可为 null）
     * @return 配置了有效固定值则返回固定值，否则原样返回 sessionMpSession
     */
    public String resolve(String sessionMpSession) {
        String fixed = properties.getOverride();
        if (isEffective(fixed)) {
            return fixed;
        }
        return sessionMpSession;
    }

    /** 配置值是否为「有效覆盖值」：非空、非空白、非 Maven {@code @..@} 占位符 */
    private static boolean isEffective(String value) {
        if (value == null || value.isBlank()) {
            return false;
        }
        // Maven 占位符未替换时视为无效，避免误用（与 FixedMpSessionFilter 一致）
        return !(value.startsWith("@") && value.endsWith("@"));
    }
}
