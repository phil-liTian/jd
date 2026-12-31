package com.jd.mallcoo.custom.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

public class GetStorePayBarCodeResponse {

    @ApiModelProperty(value = "动态支付二维码,有效期60S)")
    private String paybarcode;

    public String getPaybarcode() {
        return paybarcode;
    }

    public void setPaybarcode(String paybarcode) {
        this.paybarcode = paybarcode;
    }
}
