package com.jd.mallcoo.service.contract.dto.v1.statistics.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("获取券核销统计列表（分页，支持按照券名称来查询） 入参")
public class GetUseStatisticsListParam {
    @ApiModelProperty(value="商场ID【必传】", required=false)
    private long MallID;

    @ApiModelProperty(value="商户ID【商户账号必传】", required=false)
    private long ShopID;

    @ApiModelProperty(value="每页展示条数 默认20", required=false)
    private int PageSize;

    @ApiModelProperty(value="当前页码 默认1", required=false)
    private int PageIndex;

    @ApiModelProperty(value="券名称查询（支持模糊查询）", required=false)
    private String Name;

    public GetUseStatisticsListParam() {
        this.PageSize = 20;
        this.PageIndex = 1;
    }

    public long getMallID() { return MallID; }
    public void setMallID(long MallID) { this.MallID = MallID; }

    public long getShopID() { return ShopID; }
    public void setShopID(long ShopID) { this.ShopID = ShopID; }

    public int getPageSize() { return PageSize; }
    public void setPageSize(int PageSize) { this.PageSize = PageSize; }

    public int getPageIndex() { return PageIndex; }
    public void setPageIndex(int PageIndex) { this.PageIndex = PageIndex; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}