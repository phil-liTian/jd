package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class GetProductDayPartStockListResponse {

    /**
     * 分时日期
     */
    @ApiModelProperty(value = "分时日期")
    private String daypartDate;

    /**
     * 场次类型 1日间场 2夜间场
     */
    @ApiModelProperty(value = "场次类型 1日间场 2夜间场")
    private String daypartType;

    /**
     * 场次名称
     */
    @ApiModelProperty(value = "场次名称")
    private String daypartName;

    /**
     * 场次开始时间
     */
    @ApiModelProperty(value = "场次开始时间")
    private String daypartStartTime;

    /**
     * 场次结束时间
     */
    @ApiModelProperty(value = "场次结束时间")
    private String daypartEndTime;

    /**
     * 库存 -1 不限
     */
    @ApiModelProperty(value = "库存 -1 不限")
    private int stock;

    public String getDaypartDate() {
        return daypartDate;
    }

    public void setDaypartDate(String daypartDate) {
        this.daypartDate = daypartDate;
    }

    public String getDaypartType() {
        return daypartType;
    }

    public void setDaypartType(String daypartType) {
        this.daypartType = daypartType;
    }

    public String getDaypartName() {
        return daypartName;
    }

    public void setDaypartName(String daypartName) {
        this.daypartName = daypartName;
    }

    public String getDaypartStartTime() {
        return daypartStartTime;
    }

    public void setDaypartStartTime(String daypartStartTime) {
        this.daypartStartTime = daypartStartTime;
    }

    public String getDaypartEndTime() {
        return daypartEndTime;
    }

    public void setDaypartEndTime(String daypartEndTime) {
        this.daypartEndTime = daypartEndTime;
    }

    public int getStock() {
        return stock;
    }

    public void setStock(int stock) {
        this.stock = stock;
    }
}
