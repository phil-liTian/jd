package com.phil.mall.config;

import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

/**
 * 微信公众号配置。明文模式下仅需 token 做签名校验，无需 appId/EncodingAESKey。
 */
@Data
@Configuration
@ConfigurationProperties(prefix = "wx")
public class WxConfig {

    /** 公众号服务器配置里填写的 Token，用于校验请求来自微信服务器 */
    private String token;

    /** 触发发送验证码的关键词（用户发送的文本包含此词即触发） */
    private String keyword;

    private Code code = new Code();

    @Data
    public static class Code {
        /** 验证码有效期（秒） */
        private long validTime = 300;

        /** 验证码位数 */
        private int length = 6;

        /** Redis key 前缀，完整 key 为 prefix + openid */
        private String prefix = "wx:code:";
    }
}
