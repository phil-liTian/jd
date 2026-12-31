package com.jd.paas.custom.api.contract.request.longPicture;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
public class GetLongPictureRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;
    /**
     * 一页显示多少条
     */
    @JsonProperty("PageSize")
    private Integer pageSize;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getPageIndex() {
        return pageIndex==null?1:pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize==null?10:pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}
