package cn.mallcoo.ai.gateway.config;

import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import lombok.RequiredArgsConstructor;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

/**
 * 注册 mpuser 登录拦截器，保护所有业务路径。
 *
 * <p>SSE /api/troubleshoot/events 不排除：mp_session cookie 同源自动携带，连接建立时校验一次。
 * 监控端点 /actuator/** 走独立 9595 端口（management.server.port），不经过本 servlet 容器，无需排除。
 *
 * <p>dev 旁路模式（mallcoo.auth.bypass.enabled=true）下跳过 LoginInterceptor 注册，
 * 不调 mpuser.api.url，便于本地无法连通认证域时调试。
 */
@Configuration
@RequiredArgsConstructor
public class WebAppConfig implements WebMvcConfigurer {

    private final LoginInterceptor loginInterceptor;

    /** dev 认证旁路开关：true 时跳过 mpuser 鉴权拦截器（仅 dev 置 true） */
    @Value("${mallcoo.auth.bypass.enabled:false}")
    private boolean bypassAuth;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        // dev 旁路：不注册 mpuser 鉴权拦截器，跳过 mpuser.api.url 调用
        if (bypassAuth) {
            return;
        }
        registry.addInterceptor(loginInterceptor)
                .addPathPatterns("/**")
                .excludePathPatterns(
                        "/doc.html",
                        "/swagger-ui.html",
                        "/swagger-resources/**",
                        "/webjars/**",
                        "/favicon.ico",
                        "/v3/api-docs/**"
                );
    }
}
