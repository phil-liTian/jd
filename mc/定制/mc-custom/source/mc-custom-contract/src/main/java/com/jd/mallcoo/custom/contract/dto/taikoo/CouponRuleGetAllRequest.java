package com.jd.mallcoo.custom.contract.dto.taikoo;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class CouponRuleGetAllRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "当前页码",name = "PageIndex")
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    @ApiModelProperty(value = "每页条数",name = "PageSize")
    @JsonProperty("PageSize")
    private Integer pageSize;

    @ApiModelProperty(value = "卡券类型",name = "CouponType")
    @JsonProperty("CouponType")
    private Integer couponType;

    @ApiModelProperty(value = "开始时间",name = "StartTime")
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private DateTime startTime;

    @ApiModelProperty(value = "结束时间",name = "EndTime")
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private DateTime endTime;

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

    public Integer getCouponType() {
        return couponType;
    }

    public void setCouponType(Integer couponType) {
        this.couponType = couponType;
    }

    public DateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(DateTime startTime) {
        this.startTime = startTime;
    }

    public DateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(DateTime endTime) {
        this.endTime = endTime;
    }

    @Override
    public String validate() {
        return null;
    }

}
