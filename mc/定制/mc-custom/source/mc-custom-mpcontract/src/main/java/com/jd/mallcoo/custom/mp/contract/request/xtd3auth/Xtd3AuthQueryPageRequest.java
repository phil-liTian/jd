package com.jd.mallcoo.custom.mp.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 后台审核列表分页查询
 */
public class Xtd3AuthQueryPageRequest extends BaseMallIDRequest {

    @JsonProperty("Status")
    @ApiModelProperty(value = "审核状态：1=审核中 2=已认证 3=已驳回 4=已解除，可选")
    private Integer status;

    @JsonProperty("Keyword")
    @ApiModelProperty(value = "搜索关键词（姓名/手机号/公司），可选")
    private String keyword;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getKeyword() { return keyword; }
    public void setKeyword(String keyword) { this.keyword = keyword; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}
