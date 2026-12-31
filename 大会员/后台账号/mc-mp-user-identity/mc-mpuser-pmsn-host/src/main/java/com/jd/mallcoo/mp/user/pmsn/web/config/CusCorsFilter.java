package com.jd.mallcoo.mp.user.pmsn.web.config;

import com.jd.mallcoo.framework.utils.SpringContextUtil;
import com.jd.mallcoo.trace.utility.ConfigUtil;
import com.jd.mallcoo.trace.utility.TraceConfig;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.servlet.FilterConfig;
import javax.servlet.*;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 自定义跨域请求
 * 1. 支持配置allowed_origins
 * @author 跨域
 */
public class CusCorsFilter implements Filter {

    private static final Logger logger = LoggerFactory.getLogger(CusCorsFilter.class);

    private List<String> allowedOrigins;

    @Override
    public void doFilter(ServletRequest request, ServletResponse response, FilterChain chain)
            throws IOException, ServletException {
        HttpServletResponse res = (HttpServletResponse) response;
        HttpServletRequest req = (HttpServletRequest) request;
        String curOrigin = req.getHeader("Origin");

        String setOrigin=curOrigin == null ? "*" : curOrigin;
        var allowedOriginsString=getAllowedOrigins();
        this.allowedOrigins = StringUtils.isNotBlank(allowedOriginsString)? Arrays.asList(allowedOriginsString.split(",")):null;
        if(curOrigin!=null && allowedOrigins!=null && allowedOrigins.size()>0){
            String curOriginDomain = curOrigin.replaceFirst("(^|\\s)https?://", "");
            if (allowedOrigins.contains("*") || allowedOrigins.contains(curOriginDomain) || allowedOrigins.contains(curOrigin) ) {
                setOrigin=curOrigin;
            }else{
                setOrigin=allowedOrigins.get(0);
            }
        }

        res.addHeader("Access-Control-Allow-Credentials", "true");
        res.addHeader("Access-Control-Allow-Origin", setOrigin);
        res.setHeader("Access-Control-Allow-Methods", "POST, GET, PATCH, DELETE, PUT");
        res.setHeader("Access-Control-Max-Age", "3600");
        res.setHeader("Access-Control-Allow-Headers", "Origin, X-Requested-With, Content-Type, Accept,groupId,projectId,mallId");
        chain.doFilter(request, response);
    }

    @Override
    public void destroy() {
    }

    @Override
    public void init(FilterConfig filterConfig) throws ServletException {
    }

    public static String getAllowedOrigins() {
        try {
            CusCorsConfig config = (CusCorsConfig) SpringContextUtil.getBean(CusCorsConfig.class);
            return config.getAllowed_origins();
        } catch (Exception var1) {
            logger.error(var1.getMessage(), var1);
            return "*";
        }
    }
}
