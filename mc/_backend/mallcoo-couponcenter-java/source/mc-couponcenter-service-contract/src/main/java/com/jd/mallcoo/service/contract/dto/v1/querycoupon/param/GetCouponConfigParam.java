package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询商场卡券配置
 */
@ApiModel("查询商场卡券配置")
public class GetCouponConfigParam {
    @ApiModelProperty(value = "商场ID", required = true)
    private long mallID;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
