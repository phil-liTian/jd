package com.jd.mallcoo.service.contract.dto.v1.statistics.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

@ApiModel("核销明细列表 分页，按核销时间倒叙排列 入参")
public class GetUseDetailListParam {
    @ApiModelProperty(value="商场ID【必填】", required=false)
    private long MallID;

    @ApiModelProperty(value="ShopID【商户账号必填】", required=false)
    private long ShopID;

    @ApiModelProperty(value="券码（精确查询）", required=false)
    private String VCode;

    @ApiModelProperty(value="券模板ID", required=false)
    private long CVRID;

    @ApiModelProperty(value="时间段-开始", required=false)
    private LocalDateTime StartTime;

    @ApiModelProperty(value="时间段-结束", required=false)
    private LocalDateTime EndTime;

    @ApiModelProperty(value="每页展示条数 默认20", required=false)
    private int PageSize;

    @ApiModelProperty(value="页码", required=false)
    private int PageIndex;

    public GetUseDetailListParam() {
        this.PageSize = 20;
        this.PageIndex = 1;
    }

    public long getMallID() { return MallID; }
    public void setMallID(long MallID) { this.MallID = MallID; }

    public long getShopID() { return ShopID; }
    public void setShopID(long ShopID) { this.ShopID = ShopID; }

    public String getVCode() { return VCode; }
    public void setVCode(String VCode) { this.VCode = VCode; }

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public LocalDateTime getStartTime() { return StartTime; }
    public void setStartTime(LocalDateTime StartTime) { this.StartTime = StartTime; }

    public LocalDateTime getEndTime() { return EndTime; }
    public void setEndTime(LocalDateTime EndTime) { this.EndTime = EndTime; }

    public int getPageSize() { return PageSize; }
    public void setPageSize(int PageSize) { this.PageSize = PageSize; }

    public int getPageIndex() { return PageIndex; }
    public void setPageIndex(int PageIndex) { this.PageIndex = PageIndex; }
}