package com.jd.mallcoo.mp.mp.contract.dto.page;

import lombok.Data;

/**
 * 小程序插件
 */
@Data
public class LiteAppPluginDto {

    /**
     * 小程序插件版本
     */
    private String liteAppPluginVersion;

    /**
     * 小程序插件AppID
     */
    private String liteAppPluginAppID;

    /**
     * 小程序插件Url
     */
    private String liteAppPluginUrl;
}