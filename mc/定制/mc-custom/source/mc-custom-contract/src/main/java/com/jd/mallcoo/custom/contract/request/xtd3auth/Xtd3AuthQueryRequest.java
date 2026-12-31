package com.jd.mallcoo.custom.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 查询请求（含认证类型）
 */
public class Xtd3AuthQueryRequest extends BaseUserIdRequest {

    @JsonProperty("AuthType")
    @ApiModelProperty(value = "认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公")
    private String authType;

    public String getAuthType() { return authType; }
    public void setAuthType(String authType) { this.authType = authType; }
}
