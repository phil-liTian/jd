package com.jd.mallcoo.custom.core.client.jd.dto;

/**
 * 京东卡级配置
 * 从MallExtentionConfig读取，配置Key: JD_CARD_LEVEL
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
public class JdCardLevelConfig {

    /**
     * 京东Plus会员卡级ID
     */
    private String jdPlusLevel = "2087";

    /**
     * 默认降级卡级ID
     */
    private String defaultLevel = "2065";

    public String getJdPlusLevel() {
        return jdPlusLevel;
    }

    public void setJdPlusLevel(String jdPlusLevel) {
        this.jdPlusLevel = jdPlusLevel;
    }

    public String getDefaultLevel() {
        return defaultLevel;
    }

    public void setDefaultLevel(String defaultLevel) {
        this.defaultLevel = defaultLevel;
    }
}
