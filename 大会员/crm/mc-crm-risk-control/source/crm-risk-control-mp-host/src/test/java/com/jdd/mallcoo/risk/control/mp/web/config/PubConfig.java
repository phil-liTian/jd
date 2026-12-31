package com.jdd.mallcoo.risk.control.mp.web.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.PropertySource;

/**
 * @author yuanchengman
 * @date 2021-01-08
 */
@Configuration
@PropertySource("classpath:application-local2.properties")
public class PubConfig {
    @Value("${cookie.name}")
    private String cookieName;

    @Value("${cookie.value}")
    private String cookieValue;

    @Value("${group-id}")
    private Long groupId;

    @Value("${project-id}")
    private Long projectId;

    @Value("${mobile}")
    private String mobile;

    public String getCookieName() {
        return cookieName;
    }

    public String getCookieValue() {
        return cookieValue;
    }

    public Long getGroupId() {
        return groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public String getMobile() {
        return mobile;
    }
}
