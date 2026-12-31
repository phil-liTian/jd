package com.jd.mallcoo.open.api.web.client.memberpro.response;

import lombok.Data;

/**
 * 商场付费会员配置模型
 */
@Data
public class GetConfigByMallIDModel {
    /**
     * 是否开启付费会员
     */
    private Boolean isEnabled;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 配置信息
     */
    private Object config;
}