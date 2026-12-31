package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 查询禁用日期响应
 */
@ApiModel("查询禁用日期响应")
public class QueryBlockDatesResponse {

    @ApiModelProperty("年月 (yyyyMM格式)")
    private Integer yearMonth;

    @ApiModelProperty("禁用日期集合 (yyyy-MM-dd格式)")
    private List<String> blockDates;

    public Integer getYearMonth() {
        return yearMonth;
    }

    public void setYearMonth(Integer yearMonth) {
        this.yearMonth = yearMonth;
    }

    public List<String> getBlockDates() {
        return blockDates;
    }

    public void setBlockDates(List<String> blockDates) {
        this.blockDates = blockDates;
    }
}