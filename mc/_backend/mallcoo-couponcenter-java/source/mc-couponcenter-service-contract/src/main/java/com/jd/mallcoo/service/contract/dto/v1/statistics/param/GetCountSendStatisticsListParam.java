package com.jd.mallcoo.service.contract.dto.v1.statistics.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("券发放统计数量（分页，每日/每月 数量统计） 入参")
public class GetCountSendStatisticsListParam {
    @ApiModelProperty(value="商户ID【必传】", required=false)
    private long MallID;

    @ApiModelProperty(value="商户ID【商户账号必传】", required=false)
    private long ShopID;

    @ApiModelProperty(value="券模板ID【必传】", required=false)
    private long CVRID;

    @ApiModelProperty(value="展示方式（1：每日发券量，2：每月发券量） 默认为1", required=false)
    private int Type;

    @ApiModelProperty(value="每页显示条数 默认20", required=false)
    private int PageSize;

    @ApiModelProperty(value="当前页码（首页请传1） 默认1", required=false)
    private int PageIndex;

    public GetCountSendStatisticsListParam() {
        this.Type = 1;
        this.PageSize = 20;
        this.PageIndex = 1;
    }

    public long getMallID() { return MallID; }
    public void setMallID(long MallID) { this.MallID = MallID; }

    public long getShopID() { return ShopID; }
    public void setShopID(long ShopID) { this.ShopID = ShopID; }

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public int getType() { return Type; }
    public void setType(int Type) { this.Type = Type; }

    public int getPageSize() { return PageSize; }
    public void setPageSize(int PageSize) { this.PageSize = PageSize; }

    public int getPageIndex() { return PageIndex; }
    public void setPageIndex(int PageIndex) { this.PageIndex = PageIndex; }
}