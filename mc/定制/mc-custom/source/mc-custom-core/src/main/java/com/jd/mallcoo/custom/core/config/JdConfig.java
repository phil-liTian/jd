package com.jd.mallcoo.custom.core.config;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

/**
 * 京东配置类
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
@Configuration
@ConfigurationProperties(prefix = "jd")
public class JdConfig {

    /**
     * 京东API网关地址
     */
    private String apiGateway = "https://api.jd.com/routerjson";

    /**
     * RSA公钥(用于加密手机号，京东Plus接口需要)
     */
    private String plusPublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQC6xyEP2G80EmGrxaMnHzrm3zYySMUlh9j8FxtrblvshZ9Qep+L3czdKZz3UzcLIuVxzmXXkHm9WmFxOErYjn8Ob/1c49IakM3PFS8tR7E8k760Z0WZVkgN3pe6vu+u0p9MKof5xi6erJr/SqkK/gjes1daUGrOiVwOxIQb5vd3ZQIDAQAB";

    public String getApiGateway() {
        return apiGateway;
    }

    public void setApiGateway(String apiGateway) {
        this.apiGateway = apiGateway;
    }

    public String getPlusPublicKey() {
        return plusPublicKey;
    }

    public void setPlusPublicKey(String plusPublicKey) {
        this.plusPublicKey = plusPublicKey;
    }
}
