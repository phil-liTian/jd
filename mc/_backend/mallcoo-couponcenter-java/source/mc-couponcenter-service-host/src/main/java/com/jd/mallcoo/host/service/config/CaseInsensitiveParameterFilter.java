package com.jd.mallcoo.host.service.config;

import org.springframework.web.filter.OncePerRequestFilter;

import javax.servlet.FilterChain;
import javax.servlet.ServletException;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletRequestWrapper;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.util.Collections;
import java.util.Enumeration;
import java.util.Map;
import java.util.TreeMap;

/**
 * 入参不区分大小写
 */
public class CaseInsensitiveParameterFilter extends OncePerRequestFilter {

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response, FilterChain filterChain)
            throws ServletException, IOException {
        HttpServletRequest wrappedRequest = new CaseInsensitiveHttpServletRequestWrapper(request);
        filterChain.doFilter(wrappedRequest, response);
    }

    static class CaseInsensitiveHttpServletRequestWrapper extends HttpServletRequestWrapper {

        private final Map<String, String[]> parameterMap;

        CaseInsensitiveHttpServletRequestWrapper(HttpServletRequest request) {
            super(request);
            Map<String, String[]> originalMap = request.getParameterMap();
            Map<String, String[]> temp = new TreeMap<>(String.CASE_INSENSITIVE_ORDER);
            temp.putAll(originalMap);
            this.parameterMap = Collections.unmodifiableMap(temp);
        }

        @Override
        public String getParameter(String name) {
            if (name == null) {
                return null;
            }
            String[] values = parameterMap.get(name);
            return (values != null && values.length > 0) ? values[0] : null;
        }

        @Override
        public Map<String, String[]> getParameterMap() {
            return parameterMap;
        }

        @Override
        public Enumeration<String> getParameterNames() {
            return Collections.enumeration(parameterMap.keySet());
        }

        @Override
        public String[] getParameterValues(String name) {
            if (name == null) {
                return null;
            }
            return parameterMap.get(name);
        }
    }
}