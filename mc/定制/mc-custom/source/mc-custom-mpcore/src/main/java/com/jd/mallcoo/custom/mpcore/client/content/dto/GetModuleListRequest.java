package com.jd.mallcoo.custom.mpcore.client.content.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取模块列表请求
 */
public class GetModuleListRequest {

    @JsonProperty("MallID")
    private Integer mallID;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("PageIndex")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    private Integer pageSize;

    public Integer getMallID() {
        return mallID;
    }

    public void setMallID(Integer mallID) {
        this.mallID = mallID;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}