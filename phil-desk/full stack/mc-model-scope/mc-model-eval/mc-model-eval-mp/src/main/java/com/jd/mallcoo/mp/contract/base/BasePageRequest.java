package com.jd.mallcoo.mp.contract.base;


import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.Min;

/**
 * 分页请求通用参数类
 *
 * @author mallcoo
 */
@Schema(description = "分页请求通用参数")
public class BasePageRequest {
    /**
     * 上一次所在页的最后一条数据id
     */
    @Min(value = 0, message = "最小不能小于0")
    @Schema(description = "上一次所在页的最后一条数据id")
    private Long lastId;

    /**
     * 上一次的页索引，可以与当前页索引相同
     */
    @Min(value = 0, message = "最小不能小于0")
    @Schema(description = "上一次的页索引，可以与当前页索引相同",
            requiredMode = Schema.RequiredMode.REQUIRED)
    private int prePageIndex;

    /**
     * 页索引，从1开始。
     */
    @Min(value = 1, message = "最小不能小于1")
    @Schema(description = "页索引，从1开始", requiredMode = Schema.RequiredMode.REQUIRED)
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @Min(value = 1, message = "最小不能小于1")
    @Schema(description = "每页数量，最小为1", requiredMode = Schema.RequiredMode.REQUIRED)
    private int pageSize;

    public Long getLastId() {
        return lastId;
    }

    public void setLastId(Long lastId) {
        this.lastId = lastId;
    }

    public int getPrePageIndex() {
        return prePageIndex;
    }

    public void setPrePageIndex(int prePageIndex) {
        this.prePageIndex = prePageIndex;
    }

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
}
