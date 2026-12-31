package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class OfflineQueueRequest extends GetQueueConfigRequest {

    @ApiModelProperty(value = "用户手机号")
    private String mobile;

    @ApiModelProperty("排队人数")
    private Integer number;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }
}
