package com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto;

/**
 * @author liuxiaoqing45
 * @date 2024-03-12
 */
public class GetByMallIdRequest {
    /**
     * 商城id
     */
    private Long mallId;

    private Integer pageIndex;

    private  Integer pageSize;

    private Integer skipCount;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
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

    public Integer getSkipCount() {
        return skipCount;
    }

    public void setSkipCount(Integer skipCount) {
        this.skipCount = skipCount;
    }
}
