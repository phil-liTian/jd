package mc.jd.mallcoo.host.mp.config;

import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * Web 路由配置类
 *
 * @author mallcoo
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private LoginInterceptor loginInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        // swagger 与 CDN 公开资源不做登录验证；管理页由 AdminPageController 自行处理入口鉴权
        List<String> excludes = new ArrayList<>(Arrays.asList(
                "/doc.html", "/swagger-ui.html", "/swagger-resources/**", "/webjars/**", "/favicon.ico",
                "/actuator/prometheus", "/test/**", "/v2/api-docs",
                "/manifest", "/admin", "/admin.html", "/loader.js", "/loader.min.js", "/error"
        ));
        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns(excludes.toArray(String[]::new));
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }
}
