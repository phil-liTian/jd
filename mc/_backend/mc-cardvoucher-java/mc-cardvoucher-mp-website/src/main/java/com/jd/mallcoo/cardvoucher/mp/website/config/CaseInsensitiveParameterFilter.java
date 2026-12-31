package com.jd.mallcoo.cardvoucher.mp.website.config;

import com.jd.mallcoo.framework.utils.JsonUtil;
import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletRequestWrapper;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.filter.OncePerRequestFilter;

import java.io.IOException;
import java.util.Collections;
import java.util.Enumeration;
import java.util.HashMap;
import java.util.Map;
import java.util.TreeMap;

public class CaseInsensitiveParameterFilter extends OncePerRequestFilter {
    
    private static final Logger logger = LoggerFactory.getLogger(CaseInsensitiveParameterFilter.class);


    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response, FilterChain filterChain) throws ServletException, IOException {
        HttpServletRequest wrappedRequest = new CaseInsensitiveHttpServletRequestWrapper(request);
        filterChain.doFilter(wrappedRequest, response);
    }

    static class CaseInsensitiveHttpServletRequestWrapper extends HttpServletRequestWrapper {

        private final Map<String, String[]> parameterMap;

        CaseInsensitiveHttpServletRequestWrapper(HttpServletRequest request) {
            super(request);
            Map<String, String[]> originalMap = request.getParameterMap();
            
            // 使用 TreeMap 实现大小写不敏感
            Map<String, String[]> temp = new TreeMap<>(String.CASE_INSENSITIVE_ORDER);
            
            logger.debug("Original parameters: {}", JsonUtil.serialize(originalMap));
            
            // 同时保留原始格式和转换后的格式
            for (Map.Entry<String, String[]> entry : originalMap.entrySet()) {
                String originalKey = entry.getKey();
                String[] values = entry.getValue();
                
                // 保留原始格式
                temp.put(originalKey, values);
                logger.debug("Added original key: {}", originalKey);
                
                // 如果包含方括号，同时添加点号格式的映射
                if (originalKey != null && originalKey.contains("[")) {
                    String dotKey = convertBracketToDot(originalKey);
                    temp.put(dotKey, values);
                    logger.debug("Added dot key: {} -> {}", originalKey, dotKey);
                }
            }
            
            this.parameterMap = Collections.unmodifiableMap(temp);
            logger.debug("Final parameter map keys: {}", parameterMap.keySet());
        }

        /**
         * 将方括号语法转换为 Spring 属性路径语法
         * 数字索引保留方括号（List/Array 访问），属性名方括号转为点号
         * 例如：JoinMallList[0][Name] -> JoinMallList[0].Name
         *       PartTimeList[] -> PartTimeList
         *       ExpireMsgTime[Ahead] -> ExpireMsgTime.Ahead
         */
        private String convertBracketToDot(String key) {
            if (key == null || !key.contains("[")) {
                return key;
            }
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < key.length()) {
                if (key.charAt(i) == '[') {
                    int close = key.indexOf(']', i);
                    if (close == -1) {
                        sb.append(key.substring(i));
                        break;
                    }
                    String content = key.substring(i + 1, close);
                    if (content.isEmpty()) {
                        // 空方括号 [] 表示数组追加，直接跳过
                    } else if (content.matches("\\d+")) {
                        // 数字索引，保留方括号：[0]
                        sb.append('[').append(content).append(']');
                    } else {
                        // 属性名，转为点号：[Name] -> .Name
                        sb.append('.').append(content);
                    }
                    i = close + 1;
                } else {
                    sb.append(key.charAt(i));
                    i++;
                }
            }
            return sb.toString();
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