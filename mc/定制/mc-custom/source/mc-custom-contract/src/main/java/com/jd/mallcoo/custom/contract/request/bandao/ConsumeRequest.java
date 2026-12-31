package com.jd.mallcoo.custom.contract.request.bandao;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/11/17
 */
public class ConsumeRequest extends BaseMallIDRequest {

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    @ApiModelProperty(value = "PayType（16:visa,不传：总）", name = "支付方式")
    private Integer payType;

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }
}
