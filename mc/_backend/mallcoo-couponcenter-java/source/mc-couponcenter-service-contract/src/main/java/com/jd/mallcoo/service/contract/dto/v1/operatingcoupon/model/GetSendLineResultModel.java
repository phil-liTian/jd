package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 异步发券结果查询接口 回参DTO
 */
@ApiModel("异步发券结果查询接口 回参DTO")
public class GetSendLineResultModel extends SendCouponModel {

    @ApiModelProperty(value = "发放状态", required = false)
    private int SendState;

    public int getSendState() {
        return SendState;
    }

    public void setSendState(int SendState) {
        this.SendState = SendState;
    }
}
