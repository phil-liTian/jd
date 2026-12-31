package com.jd.mallcoo.cardvoucher.clientapp.website.config;

import com.jd.mallcoo.user.login.UserLoginInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

/**
 * Web 路由配置类
 * 对应 C#: Mc.CardVoucher.ClientApp.WebSite.Program 中的路由配置
 *
 * C# 路由配置：
 * - app.MapControllerRoute(name: "TestApi", pattern: "Test/{action}");
 * - app.MapControllerRoute(name: "DefaultApi", pattern: "api/{controller}/{action}");
 * - app.MapControllerRoute(name: "Default", pattern: "{mid}/{controller}/{action}", defaults: new { controller = "MyCoupon", action = "Index" }, constraints: new { mid = @"[\d]*" });
 *
 * Java 中通过 @RequestMapping 注解在控制器中配置
 *
 * @author mallcoo
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {

    @Autowired
    private UserLoginInterceptor userLoginInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        registry.addInterceptor(userLoginInterceptor).addPathPatterns("/**")
                .excludePathPatterns("/","/favicon.ico","/actuator/prometheus","/test/**","/swagger-resources/**", "/webjars/**", "/v2/**", "/swagger-ui.html/**");
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }
}
