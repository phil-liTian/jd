package com.jd.mallcoo.autoupdate.contract.request;

import com.alibaba.fastjson.annotation.JSONField;

/**
 * 获取升级指令Request
 * @author liangjuntang
 */
public class GetUpgradeUpdateCommandRequest implements BaseRequest {
    /**
     * 客户表ID
     */
    @JSONField(ordinal = 0)
    private String upgradeClientId;

    /**
     * 用户Key
     */
    @JSONField(ordinal = 1)
    private String userKey ;

    /**
     * 站点服务ID
     */
    @JSONField(ordinal = 2)
    private String upgradeWebSiteServiceId;

    /**
     * 客户机器ID
     */
    @JSONField(ordinal = 3)
    private String clientServiceId;

    /**
     * 获取客户表ID
     * @return
     */
    public String getUpgradeClientId() {
        return upgradeClientId;
    }

    /**
     * 设置客户表ID
     * @param upgradeClientId
     */
    public void setUpgradeClientId(String upgradeClientId) {
        this.upgradeClientId = upgradeClientId;
    }

    /**
     * 获取用户Key
     * @return
     */
    public String getUserKey() {
        return userKey;
    }

    /**
     * 设置用户Key
     * @param userKey
     */
    public void setUserKey(String userKey) {
        this.userKey = userKey;
    }

    /**
     * 获取站点服务ID
     * @return
     */
    public String getUpgradeWebSiteServiceId() {
        return upgradeWebSiteServiceId;
    }

    /**
     * 设置站点服务ID
     * @param upgradeWebSiteServiceId
     */
    public void setUpgradeWebSiteServiceId(String upgradeWebSiteServiceId) {
        this.upgradeWebSiteServiceId = upgradeWebSiteServiceId;
    }

    /**
     * 获取客户机器ID
     * @return
     */
    public String getClientServiceId() {
        return clientServiceId;
    }

    /**
     * 设置客户机器ID
     * @param clientServiceId
     */
    public void setClientServiceId(String clientServiceId) {
        this.clientServiceId = clientServiceId;
    }
}
