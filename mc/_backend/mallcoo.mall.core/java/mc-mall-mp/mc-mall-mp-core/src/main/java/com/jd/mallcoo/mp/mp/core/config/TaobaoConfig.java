package com.jd.mallcoo.mp.mp.core.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

/**
 * 淘宝配置类
 * 对应 C# WebConfig 淘宝相关配置
 */
@Configuration
public class TaobaoConfig {

    @Value("${taobao.isv.app.id:25638326}")
    private String taobaoIsvAppID;

    @Value("${taobao.isv.app.id.sand:1025638326}")
    private String taobaoIsvAppIDSand;

    @Value("${taobao.sand:false}")
    private boolean taobaoSand;

    public String getTaobaoIsvAppID() {
        return taobaoIsvAppID;
    }

    public String getTaobaoIsvAppIDSand() {
        return taobaoIsvAppIDSand;
    }

    public boolean isTaobaoSand() {
        return taobaoSand;
    }
}
