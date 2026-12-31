package com.jd.mallcoo.open.api.web.config.aigc;

import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

/**
 * AIGC配置类
 */
@Data
@Configuration
@ConfigurationProperties(prefix = "aigc")
public class AigcConfig {

    /**
     * AIGC服务地址
     */
    private Service service = new Service();

    /**
     * 系统配置
     */
    private System system = new System();

    /**
     * 环境配置
     */
    private Integer environmentType;

    @Data
    public static class Service {
        /**
         * AIGC服务URL
         */
        private String url;

        /**
         * 超时时间（秒）
         */
        private Integer timeout = 90;

        /**
         * 开放平台服务地址
         */
        private String openUrl;

        /**
         * 开放平台V2服务地址
         */
        private String open2Url;
    }

    @Data
    public static class System {
        /**
         * 系统ID
         */
        private String id;

        /**
         * 系统名称
         */
        private String name;
    }
}
