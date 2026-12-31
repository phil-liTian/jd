package com.jd.mallcoo.custom.contract.request.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class GetProductDayPartStockListRequest extends GetProductDetailRequest{

    /**
     * 日期
     * 2020-03-01
     */
    @ApiModelProperty(value = "日期")
    private String date;

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }
}
