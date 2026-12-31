package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetMyCardResponse {

    @ApiModelProperty(value = "是否开通提货卡")
    private boolean isActivate;

    @ApiModelProperty(value = "总余额")
    private String totalAmount;

    @ApiModelProperty(value = "卡数量")
    private long count;

    public boolean isActivate() {
        return isActivate;
    }

    public void setActivate(boolean activate) {
        isActivate = activate;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }
}
