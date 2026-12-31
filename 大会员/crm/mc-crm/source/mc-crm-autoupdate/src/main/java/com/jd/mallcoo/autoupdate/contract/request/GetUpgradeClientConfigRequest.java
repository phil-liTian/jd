package com.jd.mallcoo.autoupdate.contract.request;

import com.alibaba.fastjson.annotation.JSONField;

/**
 * 获取配置文件 request
 * @author liangjuntang
 */
public class GetUpgradeClientConfigRequest implements BaseRequest {
    /**
     * 配置文件id
     */
    @JSONField(ordinal = 0)
    private Integer id;
    /**
     * 站点服务客户表ID
     */
    @JSONField(ordinal = 1)
    private String upgradeClientId;
    /**
     * 用户Key
     */
    @JSONField(ordinal = 2)
    private String userKey;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getUpgradeClientId() {
        return upgradeClientId;
    }

    public void setUpgradeClientId(String upgradeClientId) {
        this.upgradeClientId = upgradeClientId;
    }

    public String getUserKey() {
        return userKey;
    }

    public void setUserKey(String userKey) {
        this.userKey = userKey;
    }
}
