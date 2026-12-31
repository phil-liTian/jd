package com.jd.mallcoo.service.contract.dto.v1.statistics.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

@ApiModel("券发放统计明细（分页，每日发放明细） 入参")
public class GetDetailSendStatisticsListParam {
    @ApiModelProperty(value="商场ID【必传】", required=false)
    private long MallID;

    @ApiModelProperty(value="商户ID【商户账号必传】", required=false)
    private long ShopID;

    @ApiModelProperty(value="券模板ID【必传】", required=false)
    private long CVRID;

    @ApiModelProperty(value="每页展示条数 默认20", required=false)
    private int PageSize;

    @ApiModelProperty(value="页码", required=false)
    private int PageIndex;

    @ApiModelProperty(value="发放开始日期 有值查此日期范围的，与结束日期配套", required=false)
    private LocalDateTime StartTime;

    @ApiModelProperty(value="发券结束日期 有值查此日期范围的，与开始日期配套", required=false)
    private LocalDateTime EndTime;

    public GetDetailSendStatisticsListParam() {
        this.PageSize = 20;
        this.PageIndex = 1;
    }

    public long getMallID() { return MallID; }
    public void setMallID(long MallID) { this.MallID = MallID; }

    public long getShopID() { return ShopID; }
    public void setShopID(long ShopID) { this.ShopID = ShopID; }

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public int getPageSize() { return PageSize; }
    public void setPageSize(int PageSize) { this.PageSize = PageSize; }

    public int getPageIndex() { return PageIndex; }
    public void setPageIndex(int PageIndex) { this.PageIndex = PageIndex; }

    public LocalDateTime getStartTime() { return StartTime; }
    public void setStartTime(LocalDateTime StartTime) { this.StartTime = StartTime; }

    public LocalDateTime getEndTime() { return EndTime; }
    public void setEndTime(LocalDateTime EndTime) { this.EndTime = EndTime; }
}