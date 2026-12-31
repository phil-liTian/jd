package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

public class DropDownMallResponse {
    /**
     * 商场id
     */
    @ApiModelProperty(value = "商场id")
    private  Long mallId;
    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称")
    private  String mallName;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
