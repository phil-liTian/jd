package com.jd.mallcoo.mp.mp.core.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * 美团配置类
 */
@Component
public class MeituanConfig {

    /**
     * 美团ISV应用Key
     * 对应C#的 WebConfig.MeituanIsvAppKey
     */
    @Value("${meituan.isv.app.key:}")
    private String meituanIsvAppKey;

    /**
     * 状态Key，用于OAuth授权流程
     */
    public static final String STATE_KEY = "meituan_state";

    /**
     * 美团授权URL
     */
    public static final String MEITUAN_AUTH_URL = "https://e.dianping.com/dz-open/merchant/auth";

    public String getMeituanIsvAppKey() {
        return meituanIsvAppKey;
    }

    public void setMeituanIsvAppKey(String meituanIsvAppKey) {
        this.meituanIsvAppKey = meituanIsvAppKey;
    }
}
