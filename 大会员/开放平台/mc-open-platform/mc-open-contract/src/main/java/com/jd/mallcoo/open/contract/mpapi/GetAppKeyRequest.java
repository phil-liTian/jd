package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Size;

/**
 * 查询应用可用签名密钥请求。
 */
public class  GetAppKeyRequest {

    /** 应用 ID。 */
    @NotBlank
    @Size(max = 64)
    private String appId;

    public String getAppId() { return appId; }
    public void setAppId(String appId) { this.appId = appId; }
}
