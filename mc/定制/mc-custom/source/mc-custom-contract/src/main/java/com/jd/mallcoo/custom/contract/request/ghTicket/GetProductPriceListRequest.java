package com.jd.mallcoo.custom.contract.request.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class GetProductPriceListRequest extends GetProductDetailRequest{

    /**
     * 开始日期
     * 2020-03-01
     */
    @ApiModelProperty(value = "开始日期")
    private String startDate;

    /**
     * 结束日期
     * 2020-03-01
     */
    @ApiModelProperty(value = "结束日期")
    private String endDate;


    public String getStartDate() {
        return startDate;
    }

    public void setStartDate(String startDate) {
        this.startDate = startDate;
    }

    public String getEndDate() {
        return endDate;
    }

    public void setEndDate(String endDate) {
        this.endDate = endDate;
    }
}
