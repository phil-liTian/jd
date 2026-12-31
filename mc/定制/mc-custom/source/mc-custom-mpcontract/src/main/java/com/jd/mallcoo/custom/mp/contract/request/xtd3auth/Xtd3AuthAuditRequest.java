package com.jd.mallcoo.custom.mp.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 后台审核操作请求
 */
public class Xtd3AuthAuditRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "认证记录ID", required = true)
    private Long id;

    @JsonProperty("Status")
    @ApiModelProperty(value = "审核结果：2=通过 3=拒绝", required = true)
    private Integer status;

    @JsonProperty("RejectReason")
    @ApiModelProperty(value = "拒绝原因（status=3时必填）")
    private String rejectReason;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getRejectReason() { return rejectReason; }
    public void setRejectReason(String rejectReason) { this.rejectReason = rejectReason; }
}
