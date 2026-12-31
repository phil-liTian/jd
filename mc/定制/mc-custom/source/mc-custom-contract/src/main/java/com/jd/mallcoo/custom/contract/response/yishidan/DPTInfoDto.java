package com.jd.mallcoo.custom.contract.response.yishidan;

import io.swagger.annotations.ApiModelProperty;

/**
 * 每日可用时段
 */
public class DPTInfoDto {

    @ApiModelProperty(value = "适用时段[开始]")
    private String timeBegin;

    @ApiModelProperty(value = "适用时段[结束]")
    private String timeEnd;

    public String getTimeBegin() {
        return timeBegin;
    }

    public void setTimeBegin(String timeBegin) {
        this.timeBegin = timeBegin;
    }

    public String getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(String timeEnd) {
        this.timeEnd = timeEnd;
    }
}