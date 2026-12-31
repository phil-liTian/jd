package com.phil.mall.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.socket.server.standard.ServerEndpointExporter;

/**
 * WebSocket 配置.
 * ServerEndpointExporter 会扫描 @ServerEndpoint 注解并注册为 WebSocket 端点.
 * 注意: 使用内置 Tomcat 时需要此 Bean; 使用独立 Tomcat 部署时无需注入, 否则会重复注册.
 */
@Configuration
public class WebSocketConfig {

    @Bean
    public ServerEndpointExporter serverEndpointExporter() {
        return new ServerEndpointExporter();
    }
}
