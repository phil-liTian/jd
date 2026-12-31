package com.jd.mallcoo.custom.contract.dto.comm;

/**
 * @Author penghaiqing3
 * @Date 2024/12/27 10:36
 * @Desc 身份认证额度增加
 */
public class AddPersonalAuthRequest {
    /**
     * 来源业务ID
     */
    private String appId;

    /**
     * 额度
     */
    private long quota;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public long getQuota() {
        return quota;
    }

    public void setQuota(long quota) {
        this.quota = quota;
    }
}
