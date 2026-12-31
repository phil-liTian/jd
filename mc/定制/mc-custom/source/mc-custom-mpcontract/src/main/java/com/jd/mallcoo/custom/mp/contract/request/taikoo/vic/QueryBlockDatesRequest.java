package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询禁用日期请求
 */
@ApiModel("查询禁用日期请求")
public class QueryBlockDatesRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "年月 (yyyyMM格式)", required = true)
    private Integer yearMonth;

    public Integer getYearMonth() {
        return yearMonth;
    }

    public void setYearMonth(Integer yearMonth) {
        this.yearMonth = yearMonth;
    }
}