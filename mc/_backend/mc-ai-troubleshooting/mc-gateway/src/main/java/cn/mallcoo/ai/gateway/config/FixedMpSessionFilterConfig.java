package cn.mallcoo.ai.gateway.config;

import cn.mallcoo.ai.gateway.security.FixedMpSessionFilter;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.Ordered;

/**
 * 注册固定 mp_session 替换 Filter（dev/test 调试用）。
 * <p>
 * mallcoo.auth.fixed-mp-session 非空时生效：在 /api/** 路径上把请求 cookie 里的
 * mp_session 替换为配置固定值，使 LoginInterceptor 用固定值调 mpuser 验证拿真实身份。
 * <p>
 * 用 FilterRegistrationBean 显式控 order（HIGHEST_PRECEDENCE），保证先于 jar 的
 * LoginFilter（@WebFilter，无法控 order）执行，确保 wrapper 在最外层。
 * urlPatterns 限定 /api/**，Swagger/actuator 不受影响。
 * 配置为空时 Filter 内部原样放行，行为零变更。
 */
@Configuration
public class FixedMpSessionFilterConfig {

    @Value("${mallcoo.auth.fixed-mp-session:}")
    private String fixedMpSession;

//    @Bean
//    public FilterRegistrationBean<FixedMpSessionFilter> fixedMpSessionFilterRegistration() {
//        FilterRegistrationBean<FixedMpSessionFilter> registration = new FilterRegistrationBean<>();
//        registration.setFilter(new FixedMpSessionFilter(fixedMpSession));
//        registration.addUrlPatterns("/api/*");
//        // 最高优先级：先于 jar 的 LoginFilter，保证 cookie 替换在最外层生效
//        registration.setOrder(Ordered.HIGHEST_PRECEDENCE);
//        registration.setName("fixedMpSessionFilter");
//        return registration;
//    }
}
