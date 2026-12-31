package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Size;

/**
 * 执行在线调试请求。
 */
public class ApiDebugRequest {

    /** 前端选中的原始接口地址。 */
    @NotBlank
    @Size(max = 2048)
    private String apiUrl;

    /** 魔方协议 Method；开放平台协议可为空。 */
    @Size(max = 256)
    private String method;

    /** 应用 ID。 */
    @NotBlank
    @Size(max = 64)
    private String appId;

    /** 选中的密钥 ID。 */
    @NotBlank
    @Size(max = 64)
    private String credentialRef;

    /** 请求体 JSON 文本。 */
    @NotBlank
    @Size(max = 262144)
    private String bodyText;

    public String getApiUrl() { return apiUrl; }
    public void setApiUrl(String apiUrl) { this.apiUrl = apiUrl; }

    public String getMethod() { return method; }
    public void setMethod(String method) { this.method = method; }

    public String getAppId() { return appId; }
    public void setAppId(String appId) { this.appId = appId; }

    public String getCredentialRef() { return credentialRef; }
    public void setCredentialRef(String credentialRef) { this.credentialRef = credentialRef; }

    public String getBodyText() { return bodyText; }
    public void setBodyText(String bodyText) { this.bodyText = bodyText; }
}
