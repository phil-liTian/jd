package com.jd.mallcoo.crm.mp.web.config;

import lombok.Data;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.HttpStatus;

import javax.servlet.FilterConfig;
import javax.servlet.*;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.util.Arrays;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 验证“Referer”头的值，并对每个提交的表单使用 one-time-nonce
 */
@ConditionalOnProperty(prefix = "security.csrf", name = "enable", havingValue = "true")
@Configuration
//@WebFilter(filterName = "refererFilter", urlPatterns = "/*")
@Data
public class RefererFilter implements Filter {

    public static final Logger logger = LoggerFactory.getLogger(RefererFilter.class);

    /**
     * 过滤器配置对象
     */
    FilterConfig filterConfig = null;

    /**
     * 是否启用
     */
    @Value("${security.csrf.enable:false}")
    private boolean enable = true;

    /**
     * 忽略的URL
     */
    @Value("${security.csrf.excludes:}")
    private String excludes;

    @Override
    public void init(FilterConfig filterConfig) throws ServletException {
        this.filterConfig = filterConfig;
    }

    @Override
    public void doFilter(ServletRequest servletRequest, ServletResponse servletResponse, FilterChain filterChain)
            throws IOException, ServletException {
        HttpServletRequest request = (HttpServletRequest) servletRequest;

        try {
            // 不启用或者已忽略的URL不拦截
            if (!enable || isExcludeUrl(request.getServletPath())) {
                filterChain.doFilter(servletRequest, servletResponse);
                return;
            }

            String referer = request.getHeader("Referer");
            String serverName = request.getServerName();
            // 判断是否存在外链请求本站
            if (referer == null || !referer.contains(serverName)) {
                logger.error("Referer过滤器 服务器：{} 当前域名：{}", serverName, referer);
                HttpServletResponse resp = (HttpServletResponse) servletResponse;
                resp.setStatus(HttpStatus.NOT_FOUND.value());
                return;
            } else {
                filterChain.doFilter(servletRequest, servletResponse);
            }
        }
        catch (Exception exception){
            logger.error("Referer过滤器 error : " + exception.getMessage());
            filterChain.doFilter(servletRequest, servletResponse);
        }
    }

    @Override
    public void destroy() {
        this.filterConfig = null;
    }

    /**
     * 判断是否为忽略的URL
     * <p>
     * <p>
     * URL路径
     *
     * @return true-忽略，false-过滤
     */
    private boolean isExcludeUrl(String url) {
        if (StringUtils.isBlank(excludes)) {
            return false;
        }
        List<String> urls = Arrays.asList(excludes.trim().split(","));
//        return urls.stream().filter(StringUtils::isNotBlank).map(pattern -> Pattern.compile("^" + pattern.trim()))
//                .map(p -> p.matcher(url)).anyMatch(Matcher::find);
        for (String uri : urls) {
            // 正则验证
            Pattern p = Pattern.compile("^" + uri);
            if (p.matcher(url).find()) {
                return true;
            }
        }
        return false;
    }
}
