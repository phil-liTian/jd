package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class CheckAPIAuthorityRequest {

    /**
     * 应用ID【必填】
     */
    @NotBlank(message = "参数不能为空")
    private String appId;

    /**
     * 应用公钥（正在使用的）【必填】
     */
    @NotBlank(message = "参数不能为空")
    private String publicKey;

    /**
     * 接口地址（用来做权限管控）【必填】
     */
    private String apiName;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }
}
