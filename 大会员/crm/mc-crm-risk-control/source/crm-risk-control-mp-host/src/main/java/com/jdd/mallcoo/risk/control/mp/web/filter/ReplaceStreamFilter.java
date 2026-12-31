package com.jdd.mallcoo.risk.control.mp.web.filter;

import javax.servlet.*;
import javax.servlet.http.HttpServletRequest;
import java.io.IOException;

/**
 * @author yuanchengman
 * @date 2021-07-01
 */
public class ReplaceStreamFilter implements Filter {
    @Override
    public void init(FilterConfig filterConfig) throws ServletException {

    }

    @Override
    public void doFilter(ServletRequest servletRequest, ServletResponse servletResponse, FilterChain filterChain) throws IOException, ServletException {
        ServletRequest requestWrapper = null;
        //获取请求中的流，将取出来的字符串，再次转换成流，然后把它放入到新request对象中,
        if (servletRequest instanceof HttpServletRequest) {
            requestWrapper = new MyRequestWrapper((HttpServletRequest) servletRequest);
        }

        // 在chain.doFiler方法中传递新的request对象
        if (requestWrapper == null) {
            filterChain.doFilter(servletRequest, servletResponse);
        } else {
            filterChain.doFilter(requestWrapper, servletResponse);
        }
    }

    @Override
    public void destroy() {

    }
}
