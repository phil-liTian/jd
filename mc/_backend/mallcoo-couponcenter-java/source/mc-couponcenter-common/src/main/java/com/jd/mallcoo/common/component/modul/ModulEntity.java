package com.jd.mallcoo.common.component.modul;

/**
 * 渠道配置实体
 *
 * @author gelian
 * @date 2022/5/25
 */
public class ModulEntity {


    /**
     * 模块接口域名
     */
    private String domainUrl;

    /**
     * 接口超时时间（单位：秒）
     */
    private int domainTimeout;

    public String getDomainUrl() {
        return this.domainUrl;
    }

    public void setDomainUrl(String domainUrl) {
        this.domainUrl = domainUrl;
    }

    public int getDomainTimeout() {
        return this.domainTimeout;
    }

    public void setDomainTimeout(int domainTimeout) {
        this.domainTimeout = domainTimeout;
    }
}
