package com.jd.mallcoo.mp.user.passport.web.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.util.StringUtils;

import javax.servlet.*;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletRequestWrapper;
import java.io.IOException;

/**
 * 站点路由前缀过滤器（双路由支持）。
 * <p>
 * 私有化部署取消 nginx 目录代理后，浏览器直接访问后端 /api/passport/xxx。本过滤器在请求
 * 最早期剥离 site.route.prefix，使下游 Controller/拦截器仍以根路径 /xxx 处理，从而同一
 * 制品兼容「有目录代理（nginx 已剥离）」与「无目录代理（后端自剥离）」两种部署。
 * <p>
 * 幂等：请求 URI 不以 prefix 开头时直接放行，故 nginx 剥离与后端剥离可共存，互不干扰。
 * <p>
 * 默认前缀 /api/passport，可通过 site.route.prefix 覆盖；置空则禁用剥离。
 */
@Component
@Order(Ordered.HIGHEST_PRECEDENCE)
public class SiteRoutePrefixFilter implements Filter {

    @Value("${site.route.prefix:/api/passport}")
    private String routePrefix;

    @Override
    public void doFilter(ServletRequest request, ServletResponse response, FilterChain chain)
            throws IOException, ServletException {
        HttpServletRequest req = (HttpServletRequest) request;
        String prefix = normalizePrefix(routePrefix);
        if (prefix == null) {
            chain.doFilter(request, response);
            return;
        }
        String uri = req.getRequestURI();
        String stripped = stripRoutePrefix(uri, prefix);
        if (stripped == null) {
            chain.doFilter(request, response);
            return;
        }
        chain.doFilter(new PrefixStrippedRequest(req, uri, stripped), response);
    }

    private static String normalizePrefix(String raw) {
        if (!StringUtils.hasText(raw)) {
            return null;
        }
        String prefix = raw.trim();
        while (prefix.endsWith("/")) {
            prefix = prefix.substring(0, prefix.length() - 1);
        }
        return prefix.isEmpty() ? null : prefix;
    }

    /**
     * 剥离前缀，返回根路径。仅当 uri 恰为 prefix 或以 prefix + "/" 开头时匹配，
     * 避免 /api/passport 误伤 /api/passport-foo 这类同前缀路径。不匹配返回 null。
     */
    public static String stripRoutePrefix(String uri, String prefix) {
        if (uri == null || prefix == null || prefix.isEmpty()) {
            return null;
        }
        if (uri.equals(prefix)) {
            return "/";
        }
        if (uri.startsWith(prefix + "/")) {
            return uri.substring(prefix.length());
        }
        return null;
    }

    private static class PrefixStrippedRequest extends HttpServletRequestWrapper {
        private final String originalUri;
        private final String strippedUri;

        PrefixStrippedRequest(HttpServletRequest request, String originalUri, String strippedUri) {
            super(request);
            this.originalUri = originalUri;
            this.strippedUri = strippedUri;
        }

        @Override
        public String getRequestURI() {
            return strippedUri;
        }

        @Override
        public String getServletPath() {
            return strippedUri;
        }

        @Override
        public StringBuffer getRequestURL() {
            // ponytail: getRequestURL = scheme://host[:port] + URI，URI 即 URL 尾部，按长度截断拼接
            StringBuffer url = super.getRequestURL();
            int tail = url.length() - originalUri.length();
            if (tail < 0) {
                tail = 0;
            }
            return new StringBuffer(url.substring(0, tail)).append(strippedUri);
        }
    }
}
