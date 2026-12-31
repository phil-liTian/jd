package com.jd.mallcoo.mp.user.passport.web.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * @author wangchongfei
 * @date 2024/4/26 17:03
 */
@Component
public class CusCorsConfig {

    @Value("${allowed_origins:*}")
    private String allowed_origins;

    public CusCorsConfig() {
    }

    public String getAllowed_origins() {
        return allowed_origins;
    }

    public void setAllowed_origins(String allowed_origins) {
        this.allowed_origins = allowed_origins;
    }
}
