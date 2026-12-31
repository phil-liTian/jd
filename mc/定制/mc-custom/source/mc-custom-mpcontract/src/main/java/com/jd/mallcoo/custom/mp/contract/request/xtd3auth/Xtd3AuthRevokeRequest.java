package com.jd.mallcoo.custom.mp.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 后台解除认证请求
 */
public class Xtd3AuthRevokeRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "认证记录ID", required = true)
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
