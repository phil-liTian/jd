package com.jd.mallcoo.common.core.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

/**
 * 应用通用设置
 *
 * @author yuanchengman
 * @date 2021-08-05
 */
@Configuration
@ConfigurationProperties
public class AppConfig {

    /**
     * 是否为Saas部署
     */
    @Value("${cloud.deploy:false}")
    private boolean cloudDeploy;

    public boolean isCloudDeploy() {
        return cloudDeploy;
    }

    public void setCloudDeploy(boolean cloudDeploy) {
        this.cloudDeploy = cloudDeploy;
    }
}
