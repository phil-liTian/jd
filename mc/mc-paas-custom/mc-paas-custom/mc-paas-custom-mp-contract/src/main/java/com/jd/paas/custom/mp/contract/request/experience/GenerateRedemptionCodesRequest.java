package com.jd.paas.custom.mp.contract.request.experience;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("生成兑换码请求")
public class GenerateRedemptionCodesRequest {

    @ApiModelProperty(value = "生成条数", required = true)
    private Integer count;

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}
