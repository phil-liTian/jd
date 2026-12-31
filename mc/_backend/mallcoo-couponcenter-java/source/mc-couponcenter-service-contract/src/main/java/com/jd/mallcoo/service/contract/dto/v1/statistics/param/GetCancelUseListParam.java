package com.jd.mallcoo.service.contract.dto.v1.statistics.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("撤销核销记录列表（分页） 入参")
public class GetCancelUseListParam {
    @ApiModelProperty(value="商场ID", required=false)
    private long MallID;

    @ApiModelProperty(value="商户ID", required=false)
    private long ShopID;

    @ApiModelProperty(value="每页展示条数 默认20", required=false)
    private int PageSize;

    @ApiModelProperty(value="当前页码 默认1", required=false)
    private int PageIndex;

    public GetCancelUseListParam() {
        this.PageSize = 20;
        this.PageIndex = 1;
        this.ShopID = 0;
    }

    public long getMallID() { return MallID; }
    public void setMallID(long MallID) { this.MallID = MallID; }

    public long getShopID() { return ShopID; }
    public void setShopID(long ShopID) { this.ShopID = ShopID; }

    public int getPageSize() { return PageSize; }
    public void setPageSize(int PageSize) { this.PageSize = PageSize; }

    public int getPageIndex() { return PageIndex; }
    public void setPageIndex(int PageIndex) { this.PageIndex = PageIndex; }
}