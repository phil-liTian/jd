package com.jd.paas.custom.service.core.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-03
 */
public class UsePageModel {
    /**
     * pageIndex
     */
    @JsonProperty("PageIndex")
    private int pageIndex ;
    /**
     * pageSize
     */
    @JsonProperty("PageSize")
    private int pageSize ;
    /**
     * 排序字段
     */
    @JsonProperty("Alias")
    private String alias ;
    /**
     * 排序方式
     */
    @JsonProperty("Direction")
    private String direction ;

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public String getAlias() {
        return alias;
    }

    public void setAlias(String alias) {
        this.alias = alias;
    }

    public String getDirection() {
        return direction;
    }

    public void setDirection(String direction) {
        this.direction = direction;
    }
}
