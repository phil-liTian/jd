package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 
 */
@ApiModel("")
public class GetCouponRuleList_In {

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PutInID;

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long putInID) {
        PutInID = putInID;
    }
}
