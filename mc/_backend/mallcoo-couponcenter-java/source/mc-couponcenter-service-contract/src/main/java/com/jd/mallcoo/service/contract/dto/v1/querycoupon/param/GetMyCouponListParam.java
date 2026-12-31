package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参
 */
@ApiModel("我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参")
public class GetMyCouponListParam extends GetMyCouponListBaseParam {
    @ApiModelProperty(value = "每页展示条数【必填，最多每页展示 200 条】", required = true)
    private int PageSize;

    @ApiModelProperty(value = "当前页码【根据页码分页方式】【当PageType为2时必填】", required = false)
    private int PageIndex;

    @ApiModelProperty(value = "当前页最小ID【根据ID分页方式】【当PageType为1时必填】[因为是倒序](首页则填写0)", required = false)
    private long MinID;

    @ApiModelProperty(value = "分页方式（1：按照ID分页，2：按照页码分页）【必填】", required = true)
    private int PageType;

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int PageSize) {
        this.PageSize = PageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int PageIndex) {
        this.PageIndex = PageIndex;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long MinID) {
        this.MinID = MinID;
    }

    public int getPageType() {
        return PageType;
    }

    public void setPageType(int PageType) {
        this.PageType = PageType;
    }

    public GetMyCouponListParam() {
        this.PageSize = 20;
        this.MinID = 0;
    }
}
