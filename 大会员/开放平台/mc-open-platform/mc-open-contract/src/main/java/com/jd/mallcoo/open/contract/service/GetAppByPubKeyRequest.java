package com.jd.mallcoo.open.contract.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetAppByPubKeyRequest {

    /**
     * 应用公钥（正在使用的）【必填】
     */
    @NotBlank(message = "参数不能为空")
    @JsonProperty("PublicKey")
    private String publicKey;

    /**
     * 接口地址（用来做权限管控）【必填】
     */
    @NotBlank(message = "参数不能为空")
    @JsonProperty("ApiName")
    private String apiName;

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
