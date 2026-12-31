package com.jd.mallcoo.open.api.web.client.dev.response;

import lombok.Data;

import java.util.Date;

/**
 * 应用信息
 */
@Data
public class AppInfo {
    /**
     * 应用ID
     */
    private String appID;

    /**
     * 应用名称
     */
    private String appName;

    /**
     * 私钥
     */
    private String privateKey;

    /**
     * 公钥
     */
    private String publicKey;

    /**
     * 是否永久有效
     */
    private Boolean isPerpetual;

    /**
     * 应用有效开始时间
     */
    private Date beginTime;

    /**
     * 应用有效结束时间
     */
    private Date endTime;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 商场名称
     */
    private String mallName;
}