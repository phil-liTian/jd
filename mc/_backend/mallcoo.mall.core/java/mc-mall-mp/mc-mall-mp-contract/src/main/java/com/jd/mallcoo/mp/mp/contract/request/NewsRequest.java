package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 通知请求
 *
 * @author mallcoo
 */
@Schema(description = "通知请求")
public class NewsRequest {

    /**
     * 类型ID 1|上线公告  2|产品更新
     */
    @Schema(description = "类型ID 1|上线公告  2|产品更新")
    private Integer categoryID;

    /**
     * 页数
     */
    @Schema(description = "页数", defaultValue = "1")
    private Integer pageIndex = 1;

    /**
     * 每页条数
     */
    @Schema(description = "每页条数", defaultValue = "10")
    private Integer pageSize = 10;

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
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
