package com.jd.mallcoo.custom.mp.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 操作日志查询请求
 */
public class Xtd3AuthLogQueryRequest extends BaseMallIDRequest {

    @JsonProperty("AuthID")
    @ApiModelProperty(value = "认证记录ID，传则查指定记录的操作日志")
    private Long authId;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public Long getAuthId() { return authId; }
    public void setAuthId(Long authId) { this.authId = authId; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}
