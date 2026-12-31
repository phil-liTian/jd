package com.jd.mallcoo.sms.center.common.headerContext;

import org.apache.commons.lang3.StringUtils;
import org.springframework.http.converter.json.MappingJackson2HttpMessageConverter;
import org.springframework.http.server.ServletServerHttpRequest;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.HandlerInterceptor;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;

/**
 * @author liuxiaoqing45
 * @date 2025/10/17
 */
@Component
public class HeaderInterceptor implements HandlerInterceptor {

    @Override
    public boolean preHandle(HttpServletRequest request,
                             HttpServletResponse response,
                             Object handler) {
        try {
            HeaderContext headerContext = new HeaderContext();
            var projectType = StringUtils.isEmpty(request.getHeader("Project-Type")) ? "" : request.getHeader("Project-Type");
            if (StringUtils.isEmpty(projectType)) {
                // if ("POST".equalsIgnoreCase(request.getMethod())) {
                /* 1. 只对 POST + JSON 才尝试读 body */
                if ("POST".equalsIgnoreCase(request.getMethod()) &&
                        request.getContentType() != null &&
                        request.getContentType().contains("application/json")) {

                    try {
                        /* 2. 直接让 Spring 反序列化一次（不会重复消费流） */
                        ProjCmd cmd =(ProjCmd) new MappingJackson2HttpMessageConverter()
                                .read(ProjCmd.class,
                                        new ServletServerHttpRequest(request));

                        projectType = cmd == null ? ""  : (StringUtils.isEmpty(cmd.getProjectType()) ? "" : cmd.getProjectType());
                    } catch (Exception ignore) {
                        /* 解析失败就拉倒，继续往下走 */
                    }
                }
                // }
            }
            headerContext.setProjectType(projectType);

            HeaderContextUtil.setContext(headerContext);
        } catch (Exception e) {

        }
        return true;
    }

    public static class ProjCmd {
        private String projectType;

        public String getProjectType() {
            return projectType;
        }

        public void setProjectType (String projectType){
            this.projectType = projectType;
        }
    }
}