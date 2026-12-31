package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 保存禁用日期请求
 */
@ApiModel("保存禁用日期请求")
public class SaveBlockDatesRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "年月 (yyyyMM格式)", required = true)
    private Integer yearMonth;

    @ApiModelProperty(value = "禁用日期集合 (yyyy-MM-dd格式)", required = true)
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