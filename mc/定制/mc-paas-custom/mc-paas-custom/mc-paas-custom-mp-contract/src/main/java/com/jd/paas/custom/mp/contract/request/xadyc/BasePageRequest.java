package com.jd.paas.custom.mp.contract.request.xadyc;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * 分页请求通用参数类
 *
 * @author mallcoo
 */
@ApiModel
public class BasePageRequest extends BaseMallIDRequest {

    /**
     * 上一次所在页的最后一条数据id
     */
    @Min(0)
    @ApiModelProperty(value = "上一次所在页的最后一条数据id")
    private Long lastId;

    /**
     * 上一次的页索引，可以与当前页索引相同
     */
    @Min(0)
    @ApiModelProperty(value = "上一次的页索引，可以与当前页索引相同", required = true)
    private int prePageIndex;

    /**
     * 页索引，从1开始。
     */
    @Min(1)
    @ApiModelProperty(value = "页索引，从1开始", required = true)
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @Min(1)
    @ApiModelProperty(value = "每页数量，最小为1", required = true)
    private int pageSize;

    /**
     * 是否使用分页,默认使用
     */
    @ApiModelProperty(value = "是否使用分页,默认使用", required = true)
    private boolean usePage = true;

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

    public boolean isUsePage() {
        return usePage;
    }

    public void setUsePage(boolean usePage) {
        this.usePage = usePage;
    }

    public void cancelPage(){
        usePage=false;
        setPageIndex(0);
    }
}
