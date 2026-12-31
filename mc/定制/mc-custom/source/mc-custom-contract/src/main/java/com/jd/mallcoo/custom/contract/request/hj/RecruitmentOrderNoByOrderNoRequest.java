package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-05-26
 */
public class RecruitmentOrderNoByOrderNoRequest extends BaseMallIDRequest {
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号",name = "OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
